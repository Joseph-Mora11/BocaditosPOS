namespace BakeryPOS.Core.Entidades;

public sealed class ReporteCorte
{
    public CorteCaja Corte { get; init; } = null!;
    public string NombreCajero { get; init; } = string.Empty;
    public IReadOnlyList<ResumenVentaProducto> ProductosVendidos { get; init; } = [];
    public IReadOnlyList<Venta> VentasCanceladas { get; init; } = [];
}
