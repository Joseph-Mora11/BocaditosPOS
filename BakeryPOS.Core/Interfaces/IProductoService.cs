using BakeryPOS.Core.Entidades;

namespace BakeryPOS.Core.Interfaces;

public interface IProductoService
{
    Task<IReadOnlyList<Producto>> ObtenerProductosAsync();
    Task<IReadOnlyList<Producto>> ObtenerProductosActivosAsync();
    Task GuardarProductoAsync(Producto producto);
    Task EliminarProductoAsync(int productoId);
}
