using Bds.BuildingBlocks.Application.Abstractions;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Bds.BuildingBlocks.Infrastructure.Documents;

public sealed class PdfRenderer : IPdfRenderer
{
    public byte[] Render(string title, IReadOnlyList<(string Heading, string Content)> sections)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        return Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(40);
            page.DefaultTextStyle(style => style.FontSize(11).FontFamily("Lato"));
            page.Header().PaddingBottom(20).Column(column =>
            {
                column.Item().Text("BDS WEBSITE").FontSize(10).FontColor(Colors.Grey.Darken1);
                column.Item().PaddingTop(8).Text(title).Bold().FontSize(18).FontColor(Colors.Blue.Darken3);
            });
            page.Content().Column(column =>
            {
                foreach (var (heading, content) in sections)
                {
                    column.Item().PaddingTop(12).Text(heading).Bold().FontSize(12);
                    column.Item().PaddingTop(4).Text(content);
                }
            });
            page.Footer().AlignCenter().Text(text =>
            {
                text.Span("Trang ");
                text.CurrentPageNumber();
                text.Span(" / ");
                text.TotalPages();
            });
        })).GeneratePdf();
    }
}
