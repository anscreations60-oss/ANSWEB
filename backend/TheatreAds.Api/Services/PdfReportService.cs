using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TheatreAds.Api.DTOs;

namespace TheatreAds.Api.Services;

public class PdfReportService
{
    static PdfReportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] ExportReportToPdf(ReportResultDto report)
    {
        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(24);
                page.DefaultTextStyle(x => x.FontSize(9).FontColor(Colors.Grey.Darken4));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(left =>
                        {
                            left.Item().Text("CineReach Theatre Advertising").FontSize(11).SemiBold().FontColor(Colors.Amber.Darken3);
                            left.Item().Text(report.ReportTitle).FontSize(17).Bold().FontColor(Colors.Grey.Darken4);
                        });
                        row.ConstantItem(180).AlignRight().Text($"Generated: {report.GeneratedAt:dd MMM yyyy HH:mm} UTC").FontSize(8).FontColor(Colors.Grey.Darken1);
                    });
                    col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                });

                page.Content().PaddingTop(12).Table(table =>
                {
                    var colCount = Math.Max(1, report.Headers.Count);
                    table.ColumnsDefinition(columns =>
                    {
                        for (int i = 0; i < colCount; i++)
                            columns.RelativeColumn();
                    });

                    table.Header(header =>
                    {
                        foreach (var h in report.Headers)
                        {
                            header.Cell().Background("#0f172a").Padding(6)
                                .Text(h).FontColor(Colors.White).Bold().FontSize(9);
                        }
                    });

                    for (int r = 0; r < report.Rows.Count; r++)
                    {
                        var bg = r % 2 == 0 ? "#ffffff" : "#f8fafc";
                        foreach (var val in report.Rows[r])
                        {
                            table.Cell().Background(bg).BorderBottom(0.5f).BorderColor("#e2e8f0").Padding(5)
                                .Text(val ?? "");
                        }
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Page ");
                    x.CurrentPageNumber();
                    x.Span(" of ");
                    x.TotalPages();
                });
            });
        });

        return doc.GeneratePdf();
    }
}
