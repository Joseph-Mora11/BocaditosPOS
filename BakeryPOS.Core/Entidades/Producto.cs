namespace BakeryPOS.Core.Entidades;

public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal PrecioVenta { get; set; }
    public bool EsCompuesto { get; set; }
    public bool Activo { get; set; }

    public ICollection<RecetaItem> Receta { get; set; } = new List<RecetaItem>();
    public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
}
