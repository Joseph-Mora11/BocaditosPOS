using BakeryPOS.Core.Entidades;

namespace BakeryPOS.Core.Interfaces;

public interface IVentaService
{
    Task RegistrarVentaAsync(Venta venta);
    Task<IReadOnlyList<Venta>> ObtenerVentasDelDiaAsync();
    Task CancelarVentaAsync(int ventaId);
}
