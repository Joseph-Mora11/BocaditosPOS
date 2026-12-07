using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BakeryPOS.Data.Servicios;

public class ProductoService(AppDbContext contexto) : IProductoService
{
    public async Task<IReadOnlyList<Producto>> ObtenerProductosAsync()
    {
        return await contexto.Productos
            .AsNoTracking()
            .Include(producto => producto.Receta)
            .ThenInclude(item => item.Insumo)
            .OrderBy(producto => producto.Nombre)
            .ToListAsync();
    }

    public async Task GuardarProductoAsync(Producto producto)
    {
        ArgumentNullException.ThrowIfNull(producto);
        ArgumentException.ThrowIfNullOrWhiteSpace(producto.Nombre);
        if (producto.PrecioVenta < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(producto), "El precio de venta no puede ser negativo.");
        }

        var idsInsumos = producto.Receta.Select(item => item.InsumoId).ToList();
        if (producto.EsCompuesto && (idsInsumos.Count == 0 || producto.Receta.Any(item => item.CantidadRequerida <= 0)))
        {
            throw new InvalidOperationException("Un producto compuesto requiere insumos y cantidades mayores que cero.");
        }

        await using var transaccion = await contexto.Database.BeginTransactionAsync();
        Producto existente;
        if (producto.Id == 0)
        {
            existente = new Producto();
            contexto.Productos.Add(existente);
        }
        else
        {
            existente = await contexto.Productos
                .Include(item => item.Receta)
                .SingleOrDefaultAsync(item => item.Id == producto.Id)
                ?? throw new InvalidOperationException($"No se encontró el producto con Id {producto.Id}.");
            contexto.RecetaItems.RemoveRange(existente.Receta);
        }

        existente.Nombre = producto.Nombre.Trim();
        existente.PrecioVenta = producto.PrecioVenta;
        existente.EsCompuesto = producto.EsCompuesto;
        existente.Activo = producto.Activo;
        existente.Receta = producto.EsCompuesto
            ? producto.Receta.Select(item => new BakeryPOS.Core.Entidades.RecetaItem
            {
                InsumoId = item.InsumoId,
                CantidadRequerida = item.CantidadRequerida
            }).ToList()
            : [];

        await contexto.SaveChangesAsync();
        producto.Id = existente.Id;
        await transaccion.CommitAsync();
    }

    public async Task EliminarProductoAsync(int productoId)
    {
        var producto = await contexto.Productos
            .Include(item => item.DetallesVenta)
            .Include(item => item.Receta)
            .SingleOrDefaultAsync(item => item.Id == productoId)
            ?? throw new InvalidOperationException($"No se encontró el producto con Id {productoId}.");

        if (producto.DetallesVenta.Count > 0)
        {
            throw new InvalidOperationException("Este producto tiene ventas históricas y no puede borrarse. Desmárcalo como activo para descontinuarlo.");
        }

        contexto.RecetaItems.RemoveRange(producto.Receta);
        contexto.Productos.Remove(producto);
        await contexto.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Producto>> ObtenerProductosActivosAsync()
    {
        return await contexto.Productos
            .AsNoTracking()
            .Where(producto => producto.Activo)
            .OrderBy(producto => producto.Nombre)
            .ToListAsync();
    }
}
