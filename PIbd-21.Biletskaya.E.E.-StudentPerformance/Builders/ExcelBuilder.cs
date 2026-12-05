using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PIbd_21.Biletskaya.E.E._StudentPerformance.Builders;

public class ExcelBuilder : IDisposable
{
    private readonly SpreadsheetDocument _document;
    private readonly WorksheetPart _worksheetPart;
    private readonly SheetData _sheetData;
    private uint _currentRow = 1;

    public ExcelBuilder(string filePath)
    {
        string directory = Path.GetDirectoryName(
            Path.GetFullPath(filePath))!;

        Directory.CreateDirectory(directory);

        if (File.Exists(filePath))
            File.Delete(filePath);

        _document = SpreadsheetDocument.Create(
            filePath,
            SpreadsheetDocumentType.Workbook);

        WorkbookPart workbookPart =
            _document.AddWorkbookPart();

        workbookPart.Workbook = new Workbook();

        _worksheetPart =
            workbookPart.AddNewPart<WorksheetPart>();

        _sheetData = new SheetData();

        _worksheetPart.Worksheet =
            new Worksheet(_sheetData);

        Columns columns = new Columns();

        columns.Append(
            new Column
            {
                Min = 1,
                Max = 1,
                Width = 45,
                CustomWidth = true
            },
            new Column
            {
                Min = 2,
                Max = 5,
                Width = 20,
                CustomWidth = true
            }
        );

        _worksheetPart.Worksheet.InsertBefore(
            columns,
            _sheetData
        );

        Sheets sheets = workbookPart.Workbook.AppendChild(
            new Sheets());

        sheets.Append(new Sheet
        {
            Id = workbookPart.GetIdOfPart(_worksheetPart),
            SheetId = 1,
            Name = "Отчет"
        });

        AddStyles(workbookPart);
    }



    private void AddStyles(WorkbookPart workbookPart)
    {
        WorkbookStylesPart stylesPart =
            workbookPart.AddNewPart<WorkbookStylesPart>();

        stylesPart.Stylesheet = new Stylesheet(
            new Fonts(
                new DocumentFormat.OpenXml.Spreadsheet.Font(
                    new FontName { Val = "Arial" },
                    new FontSize { Val = 11 }
                ),
                new DocumentFormat.OpenXml.Spreadsheet.Font(
                    new Bold(),
                    new FontName { Val = "Arial" },
                    new FontSize { Val = 16 }
                ),
                new DocumentFormat.OpenXml.Spreadsheet.Font(
                    new Bold(),
                    new FontName { Val = "Arial" },
                    new FontSize { Val = 11 }
                )
            )
            {
                Count = 3
            },

            new Fills(
                new Fill(new PatternFill
                {
                    PatternType = PatternValues.None
                }),
                new Fill(new PatternFill
                {
                    PatternType = PatternValues.Gray125
                }),
                new Fill(new PatternFill(
                    new ForegroundColor { Rgb = "FFD9EAF7" })
                {
                    PatternType = PatternValues.Solid
                }),
                new Fill(new PatternFill(
                    new ForegroundColor { Rgb = "FFE2E2E2" })
                {
                    PatternType = PatternValues.Solid
                })
            )
            {
                Count = 4
            },

            new Borders(
                new Border(),

                new Border(
                    new LeftBorder
                    {
                        Style = BorderStyleValues.Thin,
                        Color = new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }
                    },
                    new RightBorder
                    {
                        Style = BorderStyleValues.Thin,
                        Color = new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }
                    },
                    new TopBorder
                    {
                        Style = BorderStyleValues.Thin,
                        Color = new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }
                    },
                    new BottomBorder
                    {
                        Style = BorderStyleValues.Thin,
                        Color = new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }
                    },
                    new DiagonalBorder()
                )
            )
            {
                Count = 2
            },

            new CellStyleFormats(
                new CellFormat()
            )
            {
                Count = 1
            },

            new CellFormats(
                new CellFormat(),

                new CellFormat
                {
                    FontId = 1,
                    ApplyFont = true
                },

                new CellFormat
                {
                    FontId = 2,
                    FillId = 2,
                    BorderId = 1,
                    ApplyFont = true,
                    ApplyFill = true,
                    ApplyBorder = true,
                    Alignment = new Alignment
                    {
                        Horizontal = HorizontalAlignmentValues.Center,
                        Vertical = VerticalAlignmentValues.Center,
                        WrapText = true
                    },
                    ApplyAlignment = true
                },

                new CellFormat
                {
                    FontId = 0,
                    BorderId = 1,
                    ApplyFont = true,
                    ApplyBorder = true,
                    Alignment = new Alignment
                    {
                        Vertical = VerticalAlignmentValues.Center,
                        WrapText = true
                    },
                    ApplyAlignment = true
                },

                new CellFormat
                {
                    FontId = 2,
                    FillId = 3,
                    BorderId = 1,
                    ApplyFont = true,
                    ApplyFill = true,
                    ApplyBorder = true,
                    Alignment = new Alignment
                    {
                        Vertical = VerticalAlignmentValues.Center,
                        WrapText = true
                    },
                    ApplyAlignment = true
                }
            )
            {
                Count = 5
            }
        );

        stylesPart.Stylesheet.Save();
    }



    public void AddTitle(string title)
    {
        Row row = new Row { RowIndex = _currentRow++ };

        row.Append(CreateTextCell(title, 1));
        _sheetData.Append(row);
    }
    
    public void AddText(string text)
    {
        Row row = new Row { RowIndex = _currentRow++ };

        row.Append(CreateTextCell(text, 0));
        _sheetData.Append(row);
    }

    public void AddTable(
    IEnumerable<string> headers,
    IEnumerable<IEnumerable<string>> data,
    string totalLabel = "Итого",
    IEnumerable<string>? customTotalRow = null)
    {
        List<string> headerList = headers.ToList();

        if (!headerList.Any())
            throw new ArgumentException(
                "Таблица должна содержать колонки.");

        List<List<string>> rows = data
            .Select(row => row.ToList())
            .ToList();

        if (rows.Any(row => row.Count != headerList.Count))
            throw new ArgumentException(
                "Количество значений не совпадает с количеством колонок.");

        Row headerRow = new Row { RowIndex = _currentRow++ };
        headerRow.Height = 30;
        headerRow.CustomHeight = true;

        foreach (string header in headerList)
            headerRow.Append(CreateTextCell(header, 2));

        _sheetData.Append(headerRow);

        foreach (List<string> values in rows)
        {
            Row row = new Row { RowIndex = _currentRow++ };

            foreach (string value in values)
                row.Append(CreateTextCell(value, 3));

            _sheetData.Append(row);
        }

        List<string> totalValues;

        if (customTotalRow != null)
        {
            totalValues = customTotalRow.ToList();

            if (totalValues.Count != headerList.Count)
                throw new ArgumentException(
                    "Количество значений в итоговой строке не совпадает с количеством колонок.");
        }
        else
        {
            totalValues = new List<string> { totalLabel };

            foreach (var column in headerList.Skip(1).Select(
                (header, index) => new
                {
                    Index = index + 1
                }))
            {
                decimal sum = rows
                    .Select(row =>
                    {
                        string value = row[column.Index];

                        return decimal.TryParse(
                            value,
                            NumberStyles.Any,
                            CultureInfo.InvariantCulture,
                            out decimal number)
                                ? number
                                : 0;
                    })
                    .Sum();

                totalValues.Add(
                    sum.ToString(CultureInfo.InvariantCulture));
            }
        }

        Row totalRow = new Row { RowIndex = _currentRow++ };
        totalRow.Height = 22;
        totalRow.CustomHeight = true;

        foreach (string value in totalValues)
            totalRow.Append(CreateTextCell(value, 4));

        _sheetData.Append(totalRow);
    }

    private Cell CreateTextCell(string text, uint styleIndex)
    {
        return new Cell
        {
            DataType = CellValues.InlineString,
            StyleIndex = styleIndex,
            InlineString = new InlineString(
                new Text(text ?? string.Empty))
        };
    }

    public void Save()
    {
        _worksheetPart.Worksheet.Save();
        _document.WorkbookPart!.Workbook.Save();
    }

    public void Dispose()
    {
        Save();
        _document.Dispose();
    }
}
