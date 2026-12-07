namespace BakeryPOS.Core.Entidades;

public class CorteCaja
{
    public int Id { get; set; }
    public DateTime FechaApertura { get; set; }
    public DateTime FechaCierre { get; set; }
    public int UsuarioId { get; set; }
    public string? AutorizadoPor { get; set; }
    public decimal TotalVendidoSistema { get; set;}
    public decimal TotalContadoFisico { get; set; }
    public decimal Diferencia { get; set; }

    public Usuario Usuario { get; set; } = null!;
}
