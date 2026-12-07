using BakeryPOS.Core.Entidades;

namespace BakeryPOS.UI.ViewModels;

public sealed class TicketVentaViewModel(Venta venta)
{
    public Venta Venta { get; } = venta;
    public string Folio => Venta.Folio;
    public string Hora => Venta.FechaHora.ToString("HH:mm");
    public string ResumenProductos => string.Join(", ", Venta.Detalles.Select(detalle => $"{detalle.Cantidad} × {detalle.Producto.Nombre}"));
    public decimal Total => Venta.Total;
}
