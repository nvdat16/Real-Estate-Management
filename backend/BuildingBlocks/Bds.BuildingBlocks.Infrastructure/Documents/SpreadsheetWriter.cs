using System.Globalization;
using System.Text;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Models;
using ClosedXML.Excel;

namespace Bds.BuildingBlocks.Infrastructure.Documents;

public sealed class SpreadsheetWriter : ISpreadsheetWriter
{
    private const int AutoFitRows = 200;

    public byte[] Write(SpreadsheetFormat format, string sheetName, IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<object?>> rows) =>
        format == SpreadsheetFormat.Xlsx ? WriteXlsx(sheetName, headers, rows) : WriteCsv(headers, rows);

    // Spreadsheet apps execute cells that start with these characters as formulas (CSV injection).
    public static string Neutralize(string value) =>
        value.Length > 0 && value[0] is '=' or '+' or '-' or '@' or '\t' or '\r' ? "'" + value : value;

    private static byte[] WriteXlsx(string sheetName, IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<object?>> rows)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add(sheetName);
        for (var column = 0; column < headers.Count; column++)
            sheet.Cell(1, column + 1).Value = headers[column];
        sheet.Row(1).Style.Font.Bold = true;
        sheet.SheetView.FreezeRows(1);

        var rowNumber = 2;
        foreach (var row in rows)
        {
            for (var column = 0; column < row.Count; column++)
                SetCell(sheet.Cell(rowNumber, column + 1), row[column]);
            rowNumber++;
        }

        sheet.Columns(1, Math.Max(headers.Count, 1)).AdjustToContents(1, Math.Min(rowNumber, AutoFitRows));
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private static void SetCell(IXLCell cell, object? value)
    {
        switch (value)
        {
            case null:
                break;
            case string text:
                // A text cell is never evaluated; the quote prefix also keeps Excel from turning it into a formula on edit.
                cell.Value = text;
                cell.Style.IncludeQuotePrefix = Neutralize(text) != text;
                break;
            case DateTime dateTime:
                cell.Value = dateTime;
                cell.Style.DateFormat.Format = "yyyy-mm-dd hh:mm";
                break;
            case DateOnly date:
                cell.Value = date.ToDateTime(TimeOnly.MinValue);
                cell.Style.DateFormat.Format = "yyyy-mm-dd";
                break;
            case decimal number:
                cell.Value = number;
                cell.Style.NumberFormat.Format = "#,##0.##";
                break;
            case int or long or double:
                cell.Value = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                break;
            case bool flag:
                cell.Value = flag;
                break;
            default:
                SetCell(cell, Convert.ToString(value, CultureInfo.InvariantCulture) ?? "");
                break;
        }
    }

    private static byte[] WriteCsv(IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<object?>> rows)
    {
        var builder = new StringBuilder();
        AppendLine(builder, headers);
        foreach (var row in rows)
            AppendLine(builder, row.Select(Format).ToList());
        // The UTF-8 BOM makes Excel open Vietnamese text with the right encoding.
        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(builder.ToString())];
    }

    private static string Format(object? value) => value switch
    {
        null => "",
        string text => Neutralize(text),
        DateTime dateTime => dateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
        DateOnly date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => Neutralize(value.ToString() ?? ""),
    };

    private static void AppendLine(StringBuilder builder, IReadOnlyList<string> cells)
    {
        for (var i = 0; i < cells.Count; i++)
        {
            if (i > 0) builder.Append(',');
            var cell = cells[i];
            builder.Append(cell.IndexOfAny(['"', ',', ';', '\r', '\n']) >= 0 ? "\"" + cell.Replace("\"", "\"\"") + "\"" : cell);
        }
        builder.Append("\r\n");
    }
}
