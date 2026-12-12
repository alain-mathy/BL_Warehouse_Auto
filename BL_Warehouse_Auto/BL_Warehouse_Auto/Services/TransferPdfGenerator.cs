using BL_Warehouse_Auto.Shared.DTOs.Transfers;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BL_Warehouse_Auto.Services
{

    public static class TransferPdfGenerator
    {
        public static byte[] GenerateTransferSlip(TransferOrderListDto order)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1.5f, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Arial));

                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("BL WAREHOUSE LOGISTICS").FontSize(18).Bold().FontColor("#041130");
                                c.Item().Text("Central Distribution & Store Replenishment").FontSize(9).FontColor(Colors.Grey.Darken1);
                            });

                            row.ConstantItem(210).AlignRight().Column(c =>
                            {
                                c.Item().Text("TRANSFER DISPATCH SLIP").FontSize(12).Bold().FontColor(Colors.Blue.Darken2);
                                c.Item().Text($"Order #: {order.OrderNumber}").FontSize(11).Bold();
                                c.Item().Text($"Status: {order.Status}").FontSize(9);
                                c.Item().Text($"Created: {order.CreatedAt.ToLocalTime():yyyy-MM-dd HH:mm}").FontSize(9);
                            });
                        });

                        col.Item().PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten1);

                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                            {
                                c.Item().Text("SOURCE (WAREHOUSE DISPATCH)").FontSize(8).Bold().FontColor(Colors.Grey.Darken1);
                                c.Item().Text(order.SourceLocationDisplay).Bold();
                            });

                            row.ConstantItem(15);

                            row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(c =>
                            {
                                c.Item().Text("DESTINATION (STORE RECEIVING)").FontSize(8).Bold().FontColor(Colors.Grey.Darken1);
                                c.Item().Text(order.DestinationLocationDisplay).Bold();
                            });
                        });
                    });

                    page.Content().PaddingVertical(15).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(85);
                            columns.ConstantColumn(105);
                            columns.RelativeColumn();
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(60);
                            columns.ConstantColumn(60);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Background("#041130").Padding(5).Text("SKU").FontColor(Colors.White).Bold();
                            header.Cell().Background("#041130").Padding(5).Text("EAN Barcode").FontColor(Colors.White).Bold();
                            header.Cell().Background("#041130").Padding(5).Text("Product Description").FontColor(Colors.White).Bold();
                            header.Cell().Background("#041130").Padding(5).AlignRight().Text("Req.").FontColor(Colors.White).Bold();
                            header.Cell().Background("#041130").Padding(5).AlignRight().Text("Shipped").FontColor(Colors.White).Bold();
                            header.Cell().Background("#041130").Padding(5).AlignRight().Text("Received").FontColor(Colors.White).Bold();
                        });

                        foreach (var line in order.Lines)
                        {
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(line.Sku).Bold();
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(line.Ean);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(line.ProductName);
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(line.RequestedQuantity.ToString());
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(line.ShippedQuantity.ToString());
                            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(line.ReceivedQuantity.ToString());
                        }
                    });

                    page.Footer().Column(col =>
                    {
                        col.Item().PaddingTop(20).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Warehouse Dispatcher Signature:").FontSize(9).Bold();
                                c.Item().PaddingTop(25).LineHorizontal(1).LineColor(Colors.Grey.Medium);
                            });
                            row.ConstantItem(40);
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Store Receiver Signature:").FontSize(9).Bold();
                                c.Item().PaddingTop(25).LineHorizontal(1).LineColor(Colors.Grey.Medium);
                            });
                        });

                        col.Item().PaddingTop(10).AlignCenter().Text(x =>
                        {
                            x.Span($"Generated by BL Warehouse System ({order.OrderNumber}) - Page ");
                            x.CurrentPageNumber();
                        });
                    });
                });
            }).GeneratePdf();
        }
    }
}
