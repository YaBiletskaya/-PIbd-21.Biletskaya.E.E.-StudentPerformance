using Microsoft.Extensions.Logging;
using PIbd_21.Biletskaya.E.E._StudentPerformance.Builders;
using PIbd_21.Biletskaya.E.E._StudentPerformance.Entities;
using PIbd_21.Biletskaya.E.E._StudentPerformance.Repositories;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIbd_21.Biletskaya.E.E._StudentPerformance.Reports;

public class ExcelReport
{
    private readonly ITeacherRepository _teacherRepository;
    private readonly ITeachingAssignmentRepository _assignmentRepository;
    private readonly ITeachingAssignmentDisciplineRepository _assignmentDisciplineRepository;
    private readonly IAcademicPerformanceRepository _performanceRepository;
    private readonly ILogger _logger;

    public ExcelReport(
        ITeacherRepository teacherRepository,
        ITeachingAssignmentRepository assignmentRepository,
        ITeachingAssignmentDisciplineRepository assignmentDisciplineRepository,
        IAcademicPerformanceRepository performanceRepository,
        ILogger logger)
    {
        _teacherRepository = teacherRepository;
        _assignmentRepository = assignmentRepository;
        _assignmentDisciplineRepository = assignmentDisciplineRepository;
        _performanceRepository = performanceRepository;
        _logger = logger;
    }

    public void Generate(DateTime startDate, DateTime endDate, string filePath)
    {
        _logger.LogInformation(
            "Формирование Excel-отчета. Начало: {StartDate}, конец: {EndDate}",
            startDate, endDate);

        try
        {
            if (startDate > endDate)
                throw new ArgumentException(
                    "Начальная дата не может быть позже конечной.");

            var assignments = _assignmentRepository.ReadAll()
                .Where(x => x.AssignmentDate.Date >= startDate.Date &&
                            x.AssignmentDate.Date <= endDate.Date)
                .ToList();

            var assignmentIds = assignments
                .Select(x => x.Id)
                .ToList();

            var assignmentDisciplines = _assignmentDisciplineRepository.ReadAll()
                .Where(x => assignmentIds.Contains(x.TeachingAssignmentId))
                .ToList();

            var assignmentDisciplineIds = assignmentDisciplines
                .Select(x => x.Id)
                .ToList();

            var performances = _performanceRepository.ReadAll()
                .Where(x => assignmentDisciplineIds.Contains(x.TeachingAssignmentDisciplineId) &&
                            x.AssessmentDate.Date >= startDate.Date &&
                            x.AssessmentDate.Date <= endDate.Date)
                .ToList();

            var teachers = _teacherRepository.ReadAll().ToList();

            var assignmentsByTeacher = assignments
                .GroupBy(x => x.TeacherId)
                .ToDictionary(
                    group => group.Key,
                    group => group.ToList());

            var reportData = teachers
                .Select(teacher =>
                {
                    var teacherAssignments = assignmentsByTeacher
                        .GetValueOrDefault(teacher.Id) ?? new List<TeachingAssignment>();

                    var teacherAssignmentIds = teacherAssignments
                        .Select(a => a.Id)
                        .ToList();

                    var disciplineIds = assignmentDisciplines
                        .Where(d => teacherAssignmentIds.Contains(d.TeachingAssignmentId))
                        .Select(d => d.DisciplineId)
                        .Distinct()
                        .ToList();

                    var disciplineAssignmentIds = assignmentDisciplines
                        .Where(d => teacherAssignmentIds.Contains(d.TeachingAssignmentId))
                        .Select(d => d.Id)
                        .ToList();

                    var teacherGrades = performances
                        .Where(p => disciplineAssignmentIds.Contains(
                            p.TeachingAssignmentDisciplineId))
                        .ToList();

                    return new
                    {
                        TeacherName = $"{teacher.LastName} {teacher.FirstName} {teacher.MiddleName}",
                        AssignmentCount = teacherAssignments.Count,
                        DisciplineCount = disciplineIds.Count,
                        GradeCount = teacherGrades.Count,
                        AverageGrade = teacherGrades.Any()
                            ? teacherGrades.Average(p => p.Grade)
                            : 0
                    };
                })
                .Where(x => x.AssignmentCount > 0 ||
                            x.DisciplineCount > 0 ||
                            x.GradeCount > 0)
                .ToList();

            using (ExcelBuilder builder = new ExcelBuilder(filePath))
            {
                builder.AddTitle("Отчет по преподавателям");
                builder.AddText(
                    $"Период: {startDate:dd.MM.yyyy} — {endDate:dd.MM.yyyy}");
                builder.AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

                var rows = reportData.Select(x => new[]
                {
                        x.TeacherName,
                        x.AssignmentCount.ToString(),
                        x.DisciplineCount.ToString(),
                        x.GradeCount.ToString(),
                        x.AverageGrade.ToString("F2", CultureInfo.InvariantCulture)
                    }).ToList();

                int totalAssignments = reportData.Sum(x => x.AssignmentCount);
                int totalDisciplines = reportData.Sum(x => x.DisciplineCount);
                int totalGrades = reportData.Sum(x => x.GradeCount);

                double averageGrade = reportData.Sum(x =>
                    x.AverageGrade * x.GradeCount);

                averageGrade = totalGrades > 0
                    ? averageGrade / totalGrades
                    : 0;

                var totalRow = new[]
                {
                        "Итого",
                        totalAssignments.ToString(),
                        totalDisciplines.ToString(),
                        totalGrades.ToString(),
                        averageGrade.ToString("F2", CultureInfo.InvariantCulture)
                    };

                builder.AddTable(
                    new[]
                    {
                            "Преподаватель",
                            "Назначения",
                            "Дисциплины",
                            "Количество оценок",
                            "Средний балл"
                    },
                    rows,
                    customTotalRow: totalRow);
            }

            _logger.LogInformation(
                "Excel-отчет успешно сформирован: {FilePath}", filePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка формирования Excel-отчета");
            throw;
        }
    }
}
