using BakeryPOS.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace BakeryPOS.Data.Servicios;

public sealed class NotaVentaPdfService(AppDbContext contexto) : INotaVentaPdfService
{
    public async Task<string> GenerarPdfAsync(int ventaId)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var venta = await contexto.Ventas
            .AsNoTracking()
            .Include(item => item.Usuario)
            .Include(item => item.Detalles)
            .ThenInclude(detalle => detalle.Producto)
            .SingleOrDefaultAsync(item => item.Id == ventaId)
            ?? throw new InvalidOperationException($"No se encontró la venta con Id {ventaId}.");

        var carpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BakeryPOS", "NotasVentaPDF");
        Directory.CreateDirectory(carpeta);
        var ruta = Path.Combine(carpeta, $"Nota-{venta.Id}-{DateTime.Now:yyyyMMddHHmmssfff}.pdf");
        var fechaHoraLocal = venta.FechaHora;

        Document.Create(documento => documento.Page(pagina =>
        {
            pagina.Margin(40);
            pagina.DefaultTextStyle(estilo => estilo.FontSize(10));
            pagina.Header().Column(encabezado =>
            {
                encabezado.Item().Text("Bocaditos").FontSize(24).Bold().FontColor(Colors.Brown.Darken2);
                encabezado.Item().PaddingBottom(12).Text("Nota de venta").FontSize(16).SemiBold();
            });

            pagina.Content().Column(contenido =>
            {
                contenido.Spacing(8);
                contenido.Item().Text($"Folio: {venta.Folio}");
                contenido.Item().Text($"Fecha y hora: {fechaHoraLocal:dd/MM/yyyy HH:mm}");
                contenido.Item().PaddingBottom(8).Text($"Cajero: {venta.Usuario.Nombre}");
                contenido.Item().Table(tabla =>
                {
                    tabla.ColumnsDefinition(columnas =>
                    {
                        columnas.RelativeColumn(4);
                        columnas.RelativeColumn(1);
                        columnas.RelativeColumn(2);
                        columnas.RelativeColumn(2);
                    });
                    tabla.Header(cabecera =>
                    {
                        cabecera.Cell().Element(CeldaCabecera).Text("Producto");
                        cabecera.Cell().Element(CeldaCabecera).AlignRight().Text("Cantidad");
                        cabecera.Cell().Element(CeldaCabecera).AlignRight().Text("Precio unitario");
                        cabecera.Cell().Element(CeldaCabecera).AlignRight().Text("Subtotal");
                    });
                    foreach (var detalle in venta.Detalles)
                    {
                        tabla.Cell().Element(Celda).Text(detalle.Producto.Nombre);
                        tabla.Cell().Element(Celda).AlignRight().Text(detalle.Cantidad.ToString());
                        tabla.Cell().Element(Celda).AlignRight().Text(detalle.PrecioUnitarioHistorico.ToString("C2"));
                        tabla.Cell().Element(Celda).AlignRight().Text(detalle.Subtotal.ToString("C2"));
                    }
                });

                contenido.Item().PaddingTop(12).AlignRight().Text($"Total de la venta: {venta.Total:C2}").FontSize(14).Bold();
                contenido.Item().AlignRight().Text($"Monto recibido: {venta.MontoRecibido?.ToString("C2") ?? "No registrado"}");
                contenido.Item().AlignRight().Text($"Cambio entregado: {venta.CambioEntregado?.ToString("C2") ?? "No registrado"}");
            });

            pagina.Footer().AlignCenter().Text("Gracias por su compra").FontSize(9).FontColor(Colors.Grey.Darken1);
        })).GeneratePdf(ruta);

        return ruta;
    }

    private static IContainer CeldaCabecera(IContainer contenedor)
    {
        return contenedor.Background(Colors.Grey.Lighten3).Padding(6).DefaultTextStyle(estilo => estilo.SemiBold());
    }

    private static IContainer Celda(IContainer contenedor)
    {
        return contenedor.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(6);
    }
}
