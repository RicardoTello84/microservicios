
using System.Text;
using CuentasService.Application.DTOs;
using CuentasService.Interfaces;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;

namespace CuentasService.Application.Services;
public class ReporteAppService(IReporteRepository repo)
{
    public Task<IEnumerable<ReporteLinea>> ObtenerAsync(long clienteId, DateOnly desde, DateOnly hasta) => repo.ObtenerAsync(clienteId, desde, hasta);

    public async Task<(string filename, string contentType, byte[] data)> ExportarAsync(long clienteId, DateOnly desde, DateOnly hasta, string format)
    {
        var datos = (await repo.ObtenerAsync(clienteId, desde, hasta)).ToList();
        switch ((format ?? "json").ToLowerInvariant())
        {
            case "csv":
                var sb = new StringBuilder();
                sb.AppendLine("Fecha,Cliente,NumeroCuenta,Tipo,SaldoInicial,Estado,Movimiento,SaldoDisponible");
                foreach (var r in datos) sb.AppendLine($"{r.Fecha:yyyy-MM-dd},{r.Cliente},{r.NumeroCuenta},{r.Tipo},{r.SaldoInicial},{(r.Estado ? 1:0)},{r.Movimiento},{r.SaldoDisponible}");
                return ($"reporte_{clienteId}_{desde:yyyyMMdd}_{hasta:yyyyMMdd}.csv", "text/csv", Encoding.UTF8.GetBytes(sb.ToString()));
            case "xlsx":
                using (var wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Reporte");
                    var headers = new [] {"Fecha","Cliente","NumeroCuenta","Tipo","SaldoInicial","Estado","Movimiento","SaldoDisponible"};
                    for (int i=0;i<headers.Length;i++) ws.Cell(1,i+1).Value = headers[i];
                    int row = 2;
                    foreach (var r in datos)
                    {
                        ws.Cell(row,1).Value = r.Fecha.ToDateTime(TimeOnly.MinValue);
                        ws.Cell(row,2).Value = r.Cliente;
                        ws.Cell(row,3).Value = r.NumeroCuenta;
                        ws.Cell(row,4).Value = r.Tipo;
                        ws.Cell(row,5).Value = r.SaldoInicial;
                        ws.Cell(row,6).Value = r.Estado ? "Activo" : "Inactivo";
                        ws.Cell(row,7).Value = r.Movimiento;
                        ws.Cell(row,8).Value = r.SaldoDisponible;
                        row++;
                    }
                    ws.Columns().AdjustToContents();
                    using var ms = new MemoryStream(); wb.SaveAs(ms);
                    return ($"reporte_{clienteId}_{desde:yyyyMMdd}_{hasta:yyyyMMdd}.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", ms.ToArray());
                }
            case "pdf":
                QuestPDF.Settings.License = LicenseType.Community;
                var doc = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Margin(30);
                        page.Header().Text($"Reporte de Movimientos — Cliente {clienteId}    {desde:yyyy-MM-dd} a {hasta:yyyy-MM-dd}").SemiBold().FontSize(14);
                        page.Content().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1); columns.RelativeColumn(2); columns.RelativeColumn(2);
                                columns.RelativeColumn(1); columns.RelativeColumn(1); columns.RelativeColumn(1);
                                columns.RelativeColumn(1); columns.RelativeColumn(1);
                            });
                            table.Header(header =>
                            {
                                header.Cell().Element(CellHeader).Text("Fecha");
                                header.Cell().Element(CellHeader).Text("Cliente");
                                header.Cell().Element(CellHeader).Text("Número");
                                header.Cell().Element(CellHeader).Text("Tipo");
                                header.Cell().Element(CellHeader).Text("Saldo Inicial");
                                header.Cell().Element(CellHeader).Text("Estado");
                                header.Cell().Element(CellHeader).Text("Movimiento");
                                header.Cell().Element(CellHeader).Text("Saldo Disp.");
                                static QuestPDF.Infrastructure.IContainer CellHeader(QuestPDF.Infrastructure.IContainer c) => c.Border(0.5f).Padding(4).Background(Colors.Grey.Lighten3);
                            });
                            foreach (var r in datos)
                            {
                                table.Cell().Element(CellBody).Text(r.Fecha.ToString("yyyy-MM-dd"));
                                table.Cell().Element(CellBody).Text(r.Cliente);
                                table.Cell().Element(CellBody).Text(r.NumeroCuenta);
                                table.Cell().Element(CellBody).Text(r.Tipo);
                                table.Cell().Element(CellBody).Text(r.SaldoInicial.ToString("0.##"));
                                table.Cell().Element(CellBody).Text(r.Estado ? "Activo" : "Inactivo");
                                table.Cell().Element(CellBody).Text(r.Movimiento.ToString("0.##"));
                                table.Cell().Element(CellBody).Text(r.SaldoDisponible.ToString("0.##"));
                                static QuestPDF.Infrastructure.IContainer CellBody(QuestPDF.Infrastructure.IContainer c) => c.Border(0.5f).Padding(4);
                            }
                        });
                        page.Footer().AlignRight().Text(x => { x.CurrentPageNumber(); x.Span(" / "); x.TotalPages(); });
                    });
                });
                var bytes = doc.GeneratePdf();
                return ($"reporte_{clienteId}_{desde:yyyyMMdd}_{hasta:yyyyMMdd}.pdf", "application/pdf", bytes);
            default:
                var json = System.Text.Json.JsonSerializer.Serialize(datos);
                return ($"reporte_{clienteId}_{desde:yyyyMMdd}_{hasta:yyyyMMdd}.json", "application/json", Encoding.UTF8.GetBytes(json));
        }
    }
}
