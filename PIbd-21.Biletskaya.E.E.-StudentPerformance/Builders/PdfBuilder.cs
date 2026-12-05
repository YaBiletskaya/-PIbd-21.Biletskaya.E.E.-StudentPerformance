using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using PdfSharp.Fonts;

namespace PIbd_21.Biletskaya.E.E._StudentPerformance.Builders;

public class PdfBuilder : IDisposable
{
    private readonly Document _document;
    private readonly Section _section;

    private static bool _fontResolverConfigured;

    private static void ConfigureFonts()
    {
        if (_fontResolverConfigured)
            return;

        GlobalFontSettings.UseWindowsFontsUnderWindows = true;

        _fontResolverConfigured = true;
    }

    public PdfBuilder()
    {
        ConfigureFonts();

        _document = new Document();
        _document.Info.Title = "Отчет";

        _document.Styles["Normal"]!.Font.Name = "Arial";
        _document.Styles["Normal"]!.Font.Size = 10;

        _section = _document.AddSection();
    }

    public void AddTitle(string title)
    {
        Paragraph paragraph = _section.AddParagraph();

        paragraph.AddText(title);
        paragraph.Format.Font.Bold = true;
        paragraph.Format.Font.Size = 18;
        paragraph.Format.SpaceAfter =
            Unit.FromCentimeter(0.5);

        paragraph.Format.Alignment =
            ParagraphAlignment.Center;
    }

    public void AddText(string text)
    {
        Paragraph paragraph = _section.AddParagraph(text);

        paragraph.Format.SpaceAfter =
            Unit.FromCentimeter(0.3);
    }

    public void AddPieChart(
        string chartTitle,
        string[] labels,
        double[] values)
    {
        if (labels == null || values == null ||
            labels.Length == 0 ||
            labels.Length != values.Length)
        {
            throw new ArgumentException(
                "Количество подписей и значений должно совпадать.");
        }

        if (values.Any(value =>
            value < 0 ||
            double.IsNaN(value) ||
            double.IsInfinity(value)))
        {
            throw new ArgumentException(
                "Значения диаграммы должны быть неотрицательными числами.");
        }

        if (values.All(value => value == 0))
        {
            throw new ArgumentException(
                "Для построения диаграммы нужна хотя бы одна ненулевая величина.");
        }

        Paragraph titleParagraph =
            _section.AddParagraph(chartTitle);

        titleParagraph.Format.Font.Bold = true;
        titleParagraph.Format.Font.Size = 14;
        titleParagraph.Format.SpaceBefore =
            Unit.FromCentimeter(0.5);

        Chart chart = new Chart(ChartType.Pie2D);

        chart.Width = Unit.FromCentimeter(15);
        chart.Height = Unit.FromCentimeter(10);

        chart.LineFormat.Color = Colors.DarkGray;
        chart.LineFormat.Width = Unit.FromPoint(1);

        Series series = chart.SeriesCollection.AddSeries();

        series.HasDataLabel = true;
        series.DataLabel.Position =
            DataLabelPosition.Center;

        series.DataLabel.Font.Size = Unit.FromPoint(10);
        series.DataLabel.Font.Bold = true;

        foreach (double value in values)
        {
            series.Add(value);
        }

        XSeries xSeries = chart.XValues.AddXSeries();

        foreach (string label in labels)
        {
            xSeries.Add(label);
        }

        chart.RightArea.AddLegend();

        _section.Add(chart);
    }

    public void Save(string filePath)
    {
        string directory = Path.GetDirectoryName(
            Path.GetFullPath(filePath))!;

        Directory.CreateDirectory(directory);

        PdfDocumentRenderer renderer =
            new PdfDocumentRenderer();

        renderer.Document = _document;
        renderer.RenderDocument();

        renderer.PdfDocument.Save(filePath);
    }

    public void Dispose()
    {
    }
}