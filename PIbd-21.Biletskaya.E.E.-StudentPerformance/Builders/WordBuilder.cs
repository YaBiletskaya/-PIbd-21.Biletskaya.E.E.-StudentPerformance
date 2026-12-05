using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIbd_21.Biletskaya.E.E._StudentPerformance.Builders;

public class WordBuilder : IDisposable
{
    private readonly WordprocessingDocument _document;
    private readonly Body _body;

    public WordBuilder(string filePath)
    {
        string? directory = Path.GetDirectoryName(
            Path.GetFullPath(filePath));

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        if (File.Exists(filePath))
            File.Delete(filePath);

        _document = WordprocessingDocument.Create(
            filePath,
            WordprocessingDocumentType.Document);

        MainDocumentPart mainPart =
            _document.AddMainDocumentPart();

        mainPart.Document = new Document(new Body());
        _body = mainPart.Document.Body!;
    }

    public void AddTitle(string title)
    {
        Paragraph paragraph = new Paragraph();

        Run run = new Run(
            new RunProperties(
                new Bold(),
                new FontSize { Val = "32" }),
            new Text(title));

        paragraph.Append(run);
        _body.Append(paragraph);
    }

    public void AddText(string text)
    {
        Paragraph paragraph = new Paragraph();
        paragraph.Append(new Run(new Text(text)));
        _body.Append(paragraph);
    }

    public void AddTable(
        IEnumerable<string> headers,
        IEnumerable<IEnumerable<string>> rows,
        IEnumerable<int>? columnWidths = null)
    {
        List<string> headerList = headers.ToList();

        if (!headerList.Any())
            throw new ArgumentException(
                "Таблица должна содержать хотя бы одну колонку.");

        List<int> widths = columnWidths?.ToList()
            ?? Enumerable.Repeat(2000, headerList.Count).ToList();

        if (widths.Count != headerList.Count ||
            widths.Any(width => width <= 0))
        {
            throw new ArgumentException(
                "Количество ширин должно совпадать с количеством колонок.");
        }

        Table table = new Table();

        TableProperties properties = new TableProperties(
            new TableWidth
            {
                Width = widths.Sum().ToString(),
                Type = TableWidthUnitValues.Dxa
            },
            new TableBorders(
                new TopBorder
                {
                    Val = BorderValues.Single,
                    Size = 8
                },
                new BottomBorder
                {
                    Val = BorderValues.Single,
                    Size = 8
                },
                new LeftBorder
                {
                    Val = BorderValues.Single,
                    Size = 8
                },
                new RightBorder
                {
                    Val = BorderValues.Single,
                    Size = 8
                },
                new InsideHorizontalBorder
                {
                    Val = BorderValues.Single,
                    Size = 8
                },
                new InsideVerticalBorder
                {
                    Val = BorderValues.Single,
                    Size = 8
                }));

        table.Append(properties);

        TableGrid grid = new TableGrid();

        foreach (int width in widths)
        {
            grid.Append(new GridColumn
            {
                Width = width.ToString()
            });
        }

        table.Append(grid);

        TableRow headerRow = new TableRow();

        headerRow.Append(CreateCell(
            headerList.First(),
            widths.First(),
            true));

        foreach (var header in headerList.Skip(1).Select(
            (value, index) => new
            {
                Value = value,
                Width = widths[index + 1]
            }))
        {
            headerRow.Append(CreateCell(
                header.Value,
                header.Width,
                true));
        }

        table.Append(headerRow);

        foreach (IEnumerable<string> row in rows)
        {
            List<string> values = row.ToList();

            if (values.Count != headerList.Count)
            {
                throw new ArgumentException(
                    "Количество значений в строке не совпадает с количеством колонок.");
            }

            TableRow dataRow = new TableRow();

            foreach (var cell in values.Select(
                (value, index) => new
                {
                    Value = value ?? string.Empty,
                    Width = widths[index]
                }))
            {
                dataRow.Append(CreateCell(
                    cell.Value,
                    cell.Width,
                    false));
            }

            table.Append(dataRow);
        }

        _body.Append(table);
        _body.Append(new Paragraph());
    }

    private TableCell CreateCell(
        string text,
        int width,
        bool bold)
    {
        Run run = new Run();

        if (bold)
        {
            run.Append(new RunProperties(new Bold()));
        }

        run.Append(new Text(text ?? string.Empty)
        {
            Space = SpaceProcessingModeValues.Preserve
        });

        Paragraph paragraph = new Paragraph(run);

        TableCell cell = new TableCell(paragraph);

        cell.Append(new TableCellProperties(
            new TableCellWidth
            {
                Width = width.ToString(),
                Type = TableWidthUnitValues.Dxa
            }));

        return cell;
    }

    public void Save()
    {
        _document.MainDocumentPart!.Document.Save();
    }

    public void Dispose()
    {
        Save();
        _document.Dispose();
    }
}
