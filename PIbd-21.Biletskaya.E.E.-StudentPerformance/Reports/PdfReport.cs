using PIbd_21.Biletskaya.E.E._StudentPerformance.Builders;
using PIbd_21.Biletskaya.E.E._StudentPerformance.Entities.Enums;
using PIbd_21.Biletskaya.E.E._StudentPerformance.Repositories;
using Microsoft.Extensions.Logging;
namespace PIbd_21.Biletskaya.E.E._StudentPerformance.Reports;

public class PdfReport
{
    private readonly IAcademicPerformanceRepository _performanceRepository;
    private readonly ILogger _logger;

    public PdfReport(
        IAcademicPerformanceRepository performanceRepository,
        ILogger logger)
    {
        _performanceRepository = performanceRepository;
        _logger = logger;
    }

    public void Generate(DateTime reportDate, string filePath)
    {
        _logger.LogInformation(
            "Формирование PDF-отчета за {ReportDate}",
            reportDate);

        try
        {
            var performances = _performanceRepository.ReadAll()
                .Where(x => x.AssessmentDate.Date == reportDate.Date)
                .ToList();

            if (!performances.Any())
                throw new InvalidOperationException(
                    "За выбранную дату нет данных для отчета.");

            var chartData = performances
                .GroupBy(x => x.Options)
                .Select(x => new
                {
                    Option = x.Key,
                    Count = x.Count()
                })
                .ToList();

            string[] labels = chartData
                .Select(x => GetOptionName(x.Option))
                .ToArray();

            double[] values = chartData
                .Select(x => (double)x.Count)
                .ToArray();

            double averageGrade = performances.Average(x => x.Grade);

            using (PdfBuilder builder = new PdfBuilder())
            {
                builder.AddTitle("Отчет об успеваемости студентов");

                builder.AddText(
                    $"Дата отчета: {reportDate:dd.MM.yyyy}");

                builder.AddText(
                    $"Количество оценок: {performances.Count}");

                builder.AddText(
                    $"Средний балл: {averageGrade:F2}");

                builder.AddPieChart(
                    "Распределение по видам оценивания",
                    labels,
                    values);

                builder.Save(filePath);
            }

            _logger.LogInformation(
                "PDF-отчет успешно сформирован: {FilePath}",
                filePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Ошибка формирования PDF-отчета");

            throw;
        }
    }

    private string GetOptionName(AssessmentOptions option)
    {
        return option switch
        {
            AssessmentOptions.Exam => "Экзамен",
            AssessmentOptions.Credit => "Зачет",
            AssessmentOptions.DifferentiatedCredit => "Дифференцированный зачет",
            AssessmentOptions.Coursework => "Курсовая работа",
            AssessmentOptions.PracticalWork => "Практическая работа",
            _ => "Другой вид"
        };
    }
}
