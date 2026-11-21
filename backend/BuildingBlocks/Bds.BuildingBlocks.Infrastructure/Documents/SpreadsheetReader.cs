using System.Globalization;
using System.Text;
using Bds.BuildingBlocks.Application.Abstractions;
using Bds.BuildingBlocks.Application.Exceptions;
using Bds.BuildingBlocks.Application.Models;
using ClosedXML.Excel;

namespace Bds.BuildingBlocks.Infrastructure.Documents;

public sealed class SpreadsheetReader : ISpreadsheetReader
{
    public IReadOnlyList<SpreadsheetRow> Read(Stream content, SpreadsheetFormat format, IReadOnlyList<string> requiredHeaders, int maxRows)
    {
        // Only non-empty lines are kept; the first one is the header row.
        var lines = format == SpreadsheetFormat.Xlsx ? ReadXlsx(content, maxRows) : ReadCsv(content, maxRows);
        if (lines.Count == 0) throw AppException.BusinessRule("Tệp không có dữ liệu.");

        var header = lines[0].Cells.Select(x => x.Trim()).ToArray();
        var missing = requiredHeaders.Where(h => !header.Contains(h, StringComparer.OrdinalIgnoreCase)).ToList();
        if (missing.Count > 0) throw AppException.BusinessRule($"Tệp thiếu cột: {string.Join(", ", missing)}.");
        if (lines.Count == 1) throw AppException.BusinessRule("Tệp không có dòng dữ liệu.");

        var positions = requiredHeaders.ToDictionary(h => h,
            h => Array.FindIndex(header, x => string.Equals(x, h, StringComparison.OrdinalIgnoreCase)));
        return lines.Skip(1).Select(line => new SpreadsheetRow(line.Number, positions.ToDictionary(
                p => p.Key,
                p => p.Value < line.Cells.Count ? line.Cells[p.Value].Trim() : "",
                StringComparer.OrdinalIgnoreCase)))
            .ToList();
    }

    private static List<(int Number, IReadOnlyList<string> Cells)> ReadXlsx(Stream content, int maxRows)
    {
        XLWorkbook workbook;
        try
        {
            var buffer = new MemoryStream();
            content.CopyTo(buffer);
            buffer.Position = 0;
            workbook = new XLWorkbook(buffer);
        }
        catch (Exception ex) when (ex is not AppException)
        {
            throw AppException.BusinessRule("Không đọc được tệp Excel. Vui lòng dùng tệp .xlsx theo mẫu.");
        }

        using (workbook)
        {
            var sheet = workbook.Worksheets.First();
            var lastColumn = sheet.LastColumnUsed()?.ColumnNumber() ?? 0;
            var lines = new List<(int, IReadOnlyList<string>)>();
            foreach (var row in sheet.RowsUsed())
            {
                var cells = Enumerable.Range(1, lastColumn).Select(c => CellText(row.Cell(c).Value)).ToList();
                if (cells.All(string.IsNullOrWhiteSpace)) continue;
                lines.Add((row.RowNumber(), cells));
                EnsureLimit(lines.Count, maxRows);
            }
            return lines;
        }
    }

    private static string CellText(XLCellValue value) => value.Type switch
    {
        XLDataType.Blank => "",
        XLDataType.Number => value.GetNumber().ToString(CultureInfo.InvariantCulture),
        XLDataType.Boolean => value.GetBoolean() ? "true" : "false",
        XLDataType.DateTime => value.GetDateTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
        XLDataType.Text => value.GetText(),
        _ => value.ToString(CultureInfo.InvariantCulture),
    };

    private static List<(int Number, IReadOnlyList<string> Cells)> ReadCsv(Stream content, int maxRows)
    {
        using var reader = new StreamReader(content, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        var text = reader.ReadToEnd();
        // Excel with a Vietnamese locale saves CSV with ';' as the list separator.
        var newline = text.IndexOf('\n');
        var firstLine = newline >= 0 ? text[..newline] : text;
        var separator = firstLine.Contains(';') && !firstLine.Contains(',') ? ';' : ',';

        var lines = new List<(int, IReadOnlyList<string>)>();
        var cells = new List<string>();
        var field = new StringBuilder();
        var inQuotes = false;
        var lineNumber = 1;
        var rowStart = 1;

        void EndRow()
        {
            cells.Add(field.ToString());
            field.Clear();
            if (cells.Any(c => !string.IsNullOrWhiteSpace(c)))
            {
                lines.Add((rowStart, cells.ToList()));
                EnsureLimit(lines.Count, maxRows);
            }
            cells.Clear();
        }

        for (var i = 0; i < text.Length; i++)
        {
            var ch = text[i];
            if (inQuotes)
            {
                if (ch == '"' && i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                else if (ch == '"') inQuotes = false;
                else
                {
                    if (ch == '\n') lineNumber++;
                    field.Append(ch);
                }
                continue;
            }

            if (ch == '"') inQuotes = true;
            else if (ch == separator) { cells.Add(field.ToString()); field.Clear(); }
            else if (ch == '\n') { EndRow(); lineNumber++; rowStart = lineNumber; }
            else if (ch != '\r') field.Append(ch);
        }

        if (inQuotes) throw AppException.BusinessRule("Tệp CSV có dấu ngoặc kép chưa được đóng.");
        if (field.Length > 0 || cells.Count > 0) EndRow();
        return lines;
    }

    private static void EnsureLimit(int lines, int maxRows)
    {
        if (lines > maxRows + 1) throw AppException.BusinessRule($"Tệp vượt quá {maxRows} dòng dữ liệu.");
    }
}
