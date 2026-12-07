namespace BakeryPOS.Core.Entidades;

public class RecetaItem
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public int InsumoId { get; set; }
    public decimal CantidadRequerida { get; set; }

    public Producto Producto { get; set; } = null!;
    public Insumo Insumo { get; set; } = null!;
}
