namespace BakeryPOS.Core.Entidades;

public class Insumo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public UnidadMedida UnidadMedida { get; set; }
    public decimal StockActual { get; set; }
    public decimal StockMinimo { get; set; }
    public decimal CostoUnitario { get; set; }

    public ICollection<RecetaItem> Recetas { get; set; } = new List<RecetaItem>();
    public ICollection<MovimientoInventario> MovimientosInventario { get; set; } = new List<MovimientoInventario>();
}
