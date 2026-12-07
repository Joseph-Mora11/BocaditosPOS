namespace BakeryPOS.Core.Entidades;

public class MovimientoInventario
{
    public int Id { get; set; }
    public int InsumoId { get; set; }
    public TipoMovimiento TipoMovimiento { get; set; }
    public decimal Cantidad { get; set; }
    public DateTime FechaHora { get; set; }
    public string Motivo { get; set; } = string.Empty;

    public Insumo Insumo { get; set; } = null!;
}
