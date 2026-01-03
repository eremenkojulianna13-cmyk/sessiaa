using System.Windows.Forms;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace StoreApp
{
    public static class PdfExporter
    {
        public static void ExportToPdf(DataGridView dgv, string total)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            var rows = dgv.Rows.Cast<DataGridViewRow>()
                        .Where(r => !r.IsNewRow)
                        .Select(r => new
                        {
                            Name = r.Cells[0].Value?.ToString() ?? "",
                            Price = r.Cells[1].Value?.ToString() ?? "",
                            Quantity = r.Cells[2].Value?.ToString() ?? "0"
                        }).ToList();

            var fileName = "check.pdf";

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(20);
                    page.Content().Column(col =>
                    {
                        col.Item().Text("Чек продажу").FontSize(20).Bold().FontColor(Colors.Black);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn();
                                c.RelativeColumn();
                                c.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Назва товару").Bold();
                                header.Cell().Text("Ціна за одиницю").Bold();
                                header.Cell().Text("Кількість").Bold();
                            });

                            foreach (var r in rows)
                            {
                                table.Cell().Text(r.Name);
                                table.Cell().Text(r.Price);
                                table.Cell().Text(r.Quantity);
                            }
                        });

                        col.Item().Text(total).FontSize(16).Bold();
                    });
                });
            }).GeneratePdf(fileName);
        }
    }
}