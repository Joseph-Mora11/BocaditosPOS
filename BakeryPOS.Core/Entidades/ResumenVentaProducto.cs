namespace BakeryPOS.Core.Entidades;

public sealed class ResumenVentaProducto
{
    public string NombreProducto { get; init; } = string.Empty;
    public int Cantidad { get; init; }
    public decimal Total { get; init; }
}
