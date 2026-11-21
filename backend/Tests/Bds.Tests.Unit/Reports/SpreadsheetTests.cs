using System.Text;
using Bds.BuildingBlocks.Application.Exceptions;
using Bds.BuildingBlocks.Application.Models;
using Bds.BuildingBlocks.Infrastructure.Documents;
using ClosedXML.Excel;

namespace Bds.Tests.Unit.Reports;

public sealed class SpreadsheetTests
{
    private static readonly string[] Headers = ["Mã", "Tên dự án", "Giá"];
    private readonly SpreadsheetWriter _writer = new();
    private readonly SpreadsheetReader _reader = new();

    [Theory]
    [InlineData(SpreadsheetFormat.Csv)]
    [InlineData(SpreadsheetFormat.Xlsx)]
    public void Written_rows_are_read_back_with_vietnamese_text_and_special_characters(SpreadsheetFormat format)
    {
        var bytes = _writer.Write(format, "Dự án", Headers,
        [
            ["DA-01", "Khu đô thị \"Ánh Dương\", giai đoạn 1\nPhân khu A", 1250000000m],
            ["DA-02", "Sông Hồng; tòa B", 75.5m],
        ]);

        var rows = _reader.Read(new MemoryStream(bytes), format, Headers, 10);

        Assert.Equal(2, rows.Count);
        Assert.Equal(2, rows[0].Number);
        Assert.Equal("Khu đô thị \"Ánh Dương\", giai đoạn 1\nPhân khu A", rows[0].Get("Tên dự án"));
        Assert.Equal("1250000000", rows[0].Get("Giá"));
        Assert.Equal("Sông Hồng; tòa B", rows[1].Get("Tên dự án"));
        Assert.Equal("75.5", rows[1].Get("Giá"));
    }

    [Fact]
    public void Csv_starts_with_utf8_bom_and_neutralizes_formula_cells()
    {
        var bytes = _writer.Write(SpreadsheetFormat.Csv, "x", ["A", "B", "C"], [["=HYPERLINK(\"http://x\")", "+1", "-5"]]);

        Assert.Equal(Encoding.UTF8.GetPreamble(), bytes[..3]);
        var text = Encoding.UTF8.GetString(bytes[3..]);
        Assert.Contains("\"'=HYPERLINK(\"\"http://x\"\")\",'+1,'-5", text);
    }

    [Fact]
    public void Xlsx_stores_formula_like_text_as_plain_text()
    {
        var bytes = _writer.Write(SpreadsheetFormat.Xlsx, "x", ["A"], [["=1+1"]]);

        using var workbook = new XLWorkbook(new MemoryStream(bytes));
        var cell = workbook.Worksheet(1).Cell(2, 1);
        Assert.False(cell.HasFormula);
        Assert.True(cell.Style.IncludeQuotePrefix);
        Assert.Equal("=1+1", cell.GetText());
    }

    [Fact]
    public void Csv_saved_with_semicolons_is_detected_and_blank_lines_are_skipped()
    {
        var csv = "Mã;Tên dự án;Giá\r\n\r\nDA-01;Dự án A;100\r\n";

        var rows = _reader.Read(new MemoryStream(Encoding.UTF8.GetBytes(csv)), SpreadsheetFormat.Csv, Headers, 10);

        var row = Assert.Single(rows);
        Assert.Equal(3, row.Number);
        Assert.Equal("Dự án A", row.Get("tên dự án"));
    }

    [Fact]
    public void Missing_columns_and_too_many_rows_are_rejected()
    {
        var missing = Assert.Throws<AppException>(() => _reader.Read(
            new MemoryStream(Encoding.UTF8.GetBytes("Mã,Giá\r\nA,1\r\n")), SpreadsheetFormat.Csv, Headers, 10));
        Assert.Contains("Tên dự án", missing.Message);

        var csv = "Mã,Tên dự án,Giá\r\n" + string.Concat(Enumerable.Range(1, 4).Select(i => $"A{i},B,{i}\r\n"));
        var tooMany = Assert.Throws<AppException>(() => _reader.Read(
            new MemoryStream(Encoding.UTF8.GetBytes(csv)), SpreadsheetFormat.Csv, Headers, 3));
        Assert.Contains("3 dòng", tooMany.Message);
    }

    [Fact]
    public void Invalid_workbook_and_unclosed_quote_are_reported_in_vietnamese()
    {
        Assert.Throws<AppException>(() => _reader.Read(new MemoryStream([1, 2, 3]), SpreadsheetFormat.Xlsx, Headers, 10));
        var error = Assert.Throws<AppException>(() => _reader.Read(
            new MemoryStream(Encoding.UTF8.GetBytes("Mã,Tên dự án,Giá\r\n\"A,B,1\r\n")), SpreadsheetFormat.Csv, Headers, 10));
        Assert.Contains("ngoặc kép", error.Message);
    }
}
