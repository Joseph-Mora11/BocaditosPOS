using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BakeryPOS.Data.Servicios;

public class VentaService(AppDbContext contexto) : IVentaService
{
    public async Task<IReadOnlyList<Venta>> ObtenerVentasDelDiaAsync()
    {
        var inicioDia = DateTime.Today;
        var inicioManana = DateTime.Today.AddDays(1);
        return await contexto.Ventas
            .AsNoTracking()
            .Include(venta => venta.Detalles)
            .ThenInclude(detalle => detalle.Producto)
            .Where(venta => venta.FechaHora >= inicioDia && venta.FechaHora < inicioManana)
            .OrderByDescending(venta => venta.FechaHora)
            .ToListAsync();
    }

    public async Task CancelarVentaAsync(int ventaId)
    {
        await using var transaccion = await contexto.Database.BeginTransactionAsync();
        var venta = await contexto.Ventas
            .Include(item => item.Detalles)
            .ThenInclude(detalle => detalle.Producto)
            .ThenInclude(producto => producto.Receta)
            .ThenInclude(receta => receta.Insumo)
            .SingleOrDefaultAsync(item => item.Id == ventaId)
            ?? throw new InvalidOperationException($"No se encontró la venta con Id {ventaId}.");

        if (venta.Estado != EstadoVenta.Completada)
        {
            throw new InvalidOperationException("Solo se pueden cancelar ventas completadas.");
        }

        foreach (var detalle in venta.Detalles)
        {
            var producto = detalle.Producto;
            if (!producto.EsCompuesto)
            {
                continue;
            }

            foreach (var receta in producto.Receta)
            {
                var cantidadDevuelta = detalle.Cantidad * receta.CantidadRequerida;
                receta.Insumo.StockActual += cantidadDevuelta;
                contexto.MovimientosInventario.Add(new MovimientoInventario
                {
                    Insumo = receta.Insumo,
                    TipoMovimiento = TipoMovimiento.Ajuste,
                    Cantidad = cantidadDevuelta,
                    FechaHora = DateTime.Now,
                    Motivo = $"Devolución por cancelación de venta {venta.Folio}"
                });
            }
        }

        venta.Estado = EstadoVenta.Cancelada;
        await contexto.SaveChangesAsync();
        await transaccion.CommitAsync();
    }

    public async Task RegistrarVentaAsync(Venta venta)
    {
        ArgumentNullException.ThrowIfNull(venta);
        if (venta.Detalles.Count == 0)
        {
            throw new ArgumentException("La venta debe incluir al menos un detalle.", nameof(venta));
        }

        if (venta.Detalles.Any(detalle => detalle.Cantidad <= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(venta), "La cantidad de cada producto debe ser mayor que cero.");
        }

        await using var transaccion = await contexto.Database.BeginTransactionAsync();

        var idsProducto = venta.Detalles.Select(detalle => detalle.ProductoId).Distinct().ToList();
        var productos = await contexto.Productos
            .Include(producto => producto.Receta)
            .ThenInclude(item => item.Insumo)
            .Where(producto => idsProducto.Contains(producto.Id))
            .ToDictionaryAsync(producto => producto.Id);

        var productoFaltante = idsProducto
            .Where(id => !productos.ContainsKey(id))
            .Select(id => (int?)id)
            .FirstOrDefault();
        if (productoFaltante.HasValue)
        {
            throw new InvalidOperationException($"No se encontró el producto con Id {productoFaltante.Value}.");
        }

        foreach (var detalle in venta.Detalles)
        {
            var producto = productos[detalle.ProductoId];
            detalle.Producto = producto;
            detalle.PrecioUnitarioHistorico = producto.PrecioVenta;
            detalle.Subtotal = producto.PrecioVenta * detalle.Cantidad;

            if (!producto.EsCompuesto)
            {
                continue;
            }

            foreach (var itemReceta in producto.Receta)
            {
                var cantidadUsada = detalle.Cantidad * itemReceta.CantidadRequerida;
                itemReceta.Insumo.StockActual -= cantidadUsada;
                contexto.MovimientosInventario.Add(new MovimientoInventario
                {
                    Insumo = itemReceta.Insumo,
                    TipoMovimiento = TipoMovimiento.SalidaVenta,
                    Cantidad = cantidadUsada,
                    FechaHora = DateTime.Now,
                    Motivo = $"Venta {venta.Folio}: {producto.Nombre}"
                });
            }
        }

        venta.Total = venta.Detalles.Sum(detalle => detalle.Subtotal);
        venta.Usuario = null!;
        foreach (var detalle in venta.Detalles)
        {
            detalle.Venta = venta;
        }

        contexto.Ventas.Add(venta);
        await contexto.SaveChangesAsync();
        await transaccion.CommitAsync();
    }
}
