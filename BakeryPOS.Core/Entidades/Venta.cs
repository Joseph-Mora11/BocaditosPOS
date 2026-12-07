namespace BakeryPOS.Core.Entidades;

public class Venta
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; }
    public int UsuarioId { get; set; }
    public decimal Total { get; set; }
    public decimal? MontoRecibido { get; set; }
    public decimal? CambioEntregado { get; set; }
    public EstadoVenta Estado { get; set; }

    public Usuario Usuario { get; set; } = null!;
    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
}
