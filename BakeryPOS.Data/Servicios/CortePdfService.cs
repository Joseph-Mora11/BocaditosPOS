using BakeryPOS.Core.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BakeryPOS.Data.Servicios;

public class CortePdfService(ICorteService corteService) : ICortePdfService
{
    public async Task<string> GenerarPdfAsync(int corteId)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var reporte = await corteService.ObtenerReporteAsync(corteId);
        var carpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BakeryPOS", "CortesPDF");
        Directory.CreateDirectory(carpeta);
        var ruta = Path.Combine(carpeta, $"Corte-{corteId}.pdf");

        Document.Create(documento => documento.Page(pagina =>
        {
            pagina.Margin(40);
            pagina.DefaultTextStyle(estilo => estilo.FontSize(10));
            pagina.Header().Column(encabezado =>
            {
                encabezado.Item().Text("Bocaditos").FontSize(24).Bold().FontColor(Colors.Brown.Darken2);
                encabezado.Item().Text("Corte de caja").FontSize(16).SemiBold();
                encabezado.Item().Text($"Periodo: {reporte.Corte.FechaApertura:dd/MM/yyyy HH:mm} - {reporte.Corte.FechaCierre:dd/MM/yyyy HH:mm}");
                encabezado.Item().Text($"Cajero en turno: {reporte.NombreCajero}");
                if (!string.IsNullOrWhiteSpace(reporte.Corte.AutorizadoPor))
                {
                    encabezado.Item().PaddingBottom(16).Text($"Administrador que autorizó: {reporte.Corte.AutorizadoPor}");
                }
            });

            pagina.Content().Column(contenido =>
            {
                contenido.Spacing(8);
                contenido.Item().Text("Productos vendidos").FontSize(14).SemiBold();
                contenido.Item().Table(tabla =>
                {
                    tabla.ColumnsDefinition(columnas =>
                    {
                        columnas.RelativeColumn(4);
                        columnas.RelativeColumn(1);
                        columnas.RelativeColumn(2);
                    });
                    tabla.Header(cabecera =>
                    {
                        cabecera.Cell().Element(CeldaCabecera).Text("Producto");
                        cabecera.Cell().Element(CeldaCabecera).AlignRight().Text("Cantidad");
                        cabecera.Cell().Element(CeldaCabecera).AlignRight().Text("Total");
                    });
                    foreach (var producto in reporte.ProductosVendidos)
                    {
                        tabla.Cell().Element(Celda).Text(producto.NombreProducto);
                        tabla.Cell().Element(Celda).AlignRight().Text(producto.Cantidad.ToString());
                        tabla.Cell().Element(Celda).AlignRight().Text(producto.Total.ToString("C2"));
                    }
                });

                contenido.Item().PaddingTop(14).Text("Resumen financiero").FontSize(14).SemiBold();
                contenido.Item().Text($"Total esperado en sistema: {reporte.Corte.TotalVendidoSistema:C2}");
                contenido.Item().Text($"Efectivo contado físico: {reporte.Corte.TotalContadoFisico:C2}");
                contenido.Item().Text($"Diferencia: {reporte.Corte.Diferencia:C2}").Bold();

                contenido.Item().PaddingTop(14).Text("Ventas canceladas en el periodo").FontSize(14).SemiBold();
                if (reporte.VentasCanceladas.Count == 0)
                {
                    contenido.Item().Text("No hubo ventas canceladas.").FontColor(Colors.Grey.Darken1);
                }
                else
                {
                    foreach (var venta in reporte.VentasCanceladas)
                    {
                        contenido.Item().Text($"{venta.FechaHora:dd/MM/yyyy HH:mm} | {venta.Folio} | {venta.Total:C2}");
                    }
                }
            });

            pagina.Footer().AlignCenter().Text($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(9).FontColor(Colors.Grey.Darken1);
        })).GeneratePdf(ruta);

        return ruta;
    }

    private static QuestPDF.Infrastructure.IContainer CeldaCabecera(QuestPDF.Infrastructure.IContainer contenedor)
    {
        return contenedor.Background(Colors.Grey.Lighten3).Padding(6).DefaultTextStyle(estilo => estilo.SemiBold());
    }

    private static QuestPDF.Infrastructure.IContainer Celda(QuestPDF.Infrastructure.IContainer contenedor)
    {
        return contenedor.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6);
    }
}
