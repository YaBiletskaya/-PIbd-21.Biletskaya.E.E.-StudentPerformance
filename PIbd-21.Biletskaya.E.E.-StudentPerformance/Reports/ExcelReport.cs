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
    private readonly IDisciplineRepository _disciplineRepository;
    private readonly IDepartmentRepository _departmentRepository;

    public ExcelReport(
        ITeacherRepository teacherRepository,
        ITeachingAssignmentRepository assignmentRepository,
        ITeachingAssignmentDisciplineRepository assignmentDisciplineRepository,
        IAcademicPerformanceRepository performanceRepository,
        ILogger logger, IDisciplineRepository disciplineRepository, IDepartmentRepository departmentRepository)
    {
        _teacherRepository = teacherRepository;
        _assignmentRepository = assignmentRepository;
        _assignmentDisciplineRepository = assignmentDisciplineRepository;
        _performanceRepository = performanceRepository;
        _logger = logger;
        _disciplineRepository = disciplineRepository;
        _departmentRepository = departmentRepository;
    }


    public void Generate(
        string entityType,
        DateTime startDate,
        DateTime endDate,
        string filePath)
    {
        _logger.LogInformation(
            "Формирование Excel-отчета. Справочник: {EntityType}, период: {StartDate} — {EndDate}",
            entityType, startDate, endDate);

        try
        {
            if (startDate.Date > endDate.Date)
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
                .Where(x => assignmentDisciplineIds.Contains(
                                x.TeachingAssignmentDisciplineId) &&
                            x.AssessmentDate.Date >= startDate.Date &&
                            x.AssessmentDate.Date <= endDate.Date)
                .ToList();

            using (ExcelBuilder builder = new ExcelBuilder(filePath))
            {
                builder.AddText(
                    $"Период: {startDate:dd.MM.yyyy} — {endDate:dd.MM.yyyy}");

                builder.AddText(
                    $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

                switch (entityType)
                {
                    case "Преподаватель":
                        GenerateTeacherReport(
                            builder, assignments, assignmentDisciplines, performances);
                        break;

                    case "Дисциплина":
                        GenerateDisciplineReport(
                            builder, assignments, assignmentDisciplines, performances);
                        break;

                    case "Кафедра":
                        GenerateDepartmentReport(
                            builder, assignments, assignmentDisciplines, performances);
                        break;

                    default:
                        throw new ArgumentException(
                            "Неизвестный тип справочника.");
                }
            }

            _logger.LogInformation(
                "Excel-отчет успешно сформирован: {FilePath}", filePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Ошибка формирования Excel-отчета");
            throw;
        }
    }


    private void GenerateTeacherReport(
        ExcelBuilder builder,
        List<TeachingAssignment> assignments,
        List<TeachingAssignmentDiscipline> assignmentDisciplines,
        List<AcademicPerformance> performances)
    {
        var teachers = _teacherRepository.ReadAll().ToList();

        var assignmentsByTeacher = assignments
            .GroupBy(x => x.TeacherId)
            .ToDictionary(group => group.Key, group => group.ToList());

        var reportData = teachers
            .Select(teacher =>
            {
                var teacherAssignments = assignmentsByTeacher
                    .GetValueOrDefault(teacher.Id) ?? new List<TeachingAssignment>();

                var assignmentIds = teacherAssignments.Select(x => x.Id).ToList();

                var disciplines = assignmentDisciplines
                    .Where(x => assignmentIds.Contains(x.TeachingAssignmentId))
                    .ToList();

                var disciplineAssignmentIds = disciplines.Select(x => x.Id).ToList();

                var grades = performances
                    .Where(x => disciplineAssignmentIds.Contains(
                        x.TeachingAssignmentDisciplineId))
                    .ToList();

                return new
                {
                    Name = $"{teacher.LastName} {teacher.FirstName} {teacher.MiddleName}",
                    AssignmentCount = teacherAssignments.Count,
                    DisciplineCount = disciplines.Select(x => x.DisciplineId).Distinct().Count(),
                    GradeCount = grades.Count,
                    AverageGrade = grades.Any() ? grades.Average(x => x.Grade) : 0
                };
            })
            .Where(x => x.AssignmentCount > 0)
            .ToList();

        builder.AddTitle("Отчет по преподавателям");

        var rows = reportData.Select(x => new[]
        {
        x.Name,
        x.AssignmentCount.ToString(),
        x.DisciplineCount.ToString(),
        x.GradeCount.ToString(),
        x.AverageGrade.ToString("F2", CultureInfo.InvariantCulture)
    }).ToList();

        int totalAssignments = reportData.Sum(x => x.AssignmentCount);
        int totalDisciplines = reportData.Sum(x => x.DisciplineCount);
        int totalGrades = reportData.Sum(x => x.GradeCount);

        double averageGrade = totalGrades > 0
            ? reportData.Sum(x => x.AverageGrade * x.GradeCount) / totalGrades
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


    private void GenerateDisciplineReport(
        ExcelBuilder builder,
        List<TeachingAssignment> assignments,
        List<TeachingAssignmentDiscipline> assignmentDisciplines,
        List<AcademicPerformance> performances)
    {
        var disciplines = _disciplineRepository.ReadAll().ToList();

        var reportData = disciplines
            .Select(discipline =>
            {
                var disciplineAssignments = assignmentDisciplines
                    .Where(x => x.DisciplineId == discipline.Id &&
                                assignments.Any(a => a.Id == x.TeachingAssignmentId))
                    .ToList();

                var disciplineAssignmentIds = disciplineAssignments
                    .Select(x => x.Id)
                    .ToList();

                var grades = performances
                    .Where(x => disciplineAssignmentIds.Contains(
                        x.TeachingAssignmentDisciplineId))
                    .ToList();

                return new
                {
                    Name = discipline.Name,
                    AssignmentCount = disciplineAssignments.Count,
                    Hours = disciplineAssignments.Sum(x => x.Hours),
                    GradeCount = grades.Count,
                    AverageGrade = grades.Any() ? grades.Average(x => x.Grade) : 0
                };
            })
            .Where(x => x.AssignmentCount > 0)
            .ToList();

        builder.AddTitle("Отчет по дисциплинам");

        var rows = reportData.Select(x => new[]
        {
        x.Name,
        x.AssignmentCount.ToString(),
        x.Hours.ToString(),
        x.GradeCount.ToString(),
        x.AverageGrade.ToString("F2", CultureInfo.InvariantCulture)
    }).ToList();

        int totalAssignments = reportData.Sum(x => x.AssignmentCount);
        int totalHours = reportData.Sum(x => x.Hours);
        int totalGrades = reportData.Sum(x => x.GradeCount);

        double averageGrade = totalGrades > 0
            ? reportData.Sum(x => x.AverageGrade * x.GradeCount) / totalGrades
            : 0;

        var totalRow = new[]
        {
        "Итого",
        totalAssignments.ToString(),
        totalHours.ToString(),
        totalGrades.ToString(),
        averageGrade.ToString("F2", CultureInfo.InvariantCulture)
    };

        builder.AddTable(
            new[]
            {
            "Дисциплина",
            "Назначения",
            "Количество часов",
            "Количество оценок",
            "Средний балл"
            },
            rows,
            customTotalRow: totalRow);
    }


    private void GenerateDepartmentReport(
        ExcelBuilder builder,
        List<TeachingAssignment> assignments,
        List<TeachingAssignmentDiscipline> assignmentDisciplines,
        List<AcademicPerformance> performances)
    {
        var departments = _departmentRepository.ReadAll().ToList();

        var teachers = _teacherRepository.ReadAll().ToList();

        var reportData = departments
            .Select(department =>
            {
                var departmentAssignments = assignments
                    .Where(x => x.DepartmentId == department.Id)
                    .ToList();

                var assignmentIds = departmentAssignments
                    .Select(x => x.Id)
                    .ToList();

                var disciplines = assignmentDisciplines
                    .Where(x => assignmentIds.Contains(x.TeachingAssignmentId))
                    .ToList();

                var disciplineAssignmentIds = disciplines
                    .Select(x => x.Id)
                    .ToList();

                var grades = performances
                    .Where(x => disciplineAssignmentIds.Contains(
                        x.TeachingAssignmentDisciplineId))
                    .ToList();

                int teacherCount = departmentAssignments
                    .Select(x => x.TeacherId)
                    .Distinct()
                    .Count();

                return new
                {
                    Name = department.Name,
                    AssignmentCount = departmentAssignments.Count,
                    TeacherCount = teacherCount,
                    GradeCount = grades.Count,
                    AverageGrade = grades.Any() ? grades.Average(x => x.Grade) : 0
                };
            })
            .Where(x => x.AssignmentCount > 0)
            .ToList();

        builder.AddTitle("Отчет по кафедрам");

        var rows = reportData.Select(x => new[]
        {
        x.Name,
        x.AssignmentCount.ToString(),
        x.TeacherCount.ToString(),
        x.GradeCount.ToString(),
        x.AverageGrade.ToString("F2", CultureInfo.InvariantCulture)
    }).ToList();

        int totalAssignments = reportData.Sum(x => x.AssignmentCount);
        int totalTeachers = reportData.Sum(x => x.TeacherCount);
        int totalGrades = reportData.Sum(x => x.GradeCount);

        double averageGrade = totalGrades > 0
            ? reportData.Sum(x => x.AverageGrade * x.GradeCount) / totalGrades
            : 0;

        var totalRow = new[]
        {
        "Итого",
        totalAssignments.ToString(),
        totalTeachers.ToString(),
        totalGrades.ToString(),
        averageGrade.ToString("F2", CultureInfo.InvariantCulture)
    };

        builder.AddTable(
            new[]
            {
            "Кафедра",
            "Назначения",
            "Преподаватели",
            "Количество оценок",
            "Средний балл"
            },
            rows,
            customTotalRow: totalRow);
    }

}
