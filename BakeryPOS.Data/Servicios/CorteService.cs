using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using System.IO;
using Microsoft.EntityFrameworkCore;

namespace BakeryPOS.Data.Servicios;

public class CorteService(AppDbContext contexto) : ICorteService
{
    public async Task<IReadOnlyList<CorteCaja>> ObtenerHistorialAsync()
    {
        return await contexto.CortesCaja
            .AsNoTracking()
            .Include(corte => corte.Usuario)
            .OrderByDescending(corte => corte.FechaCierre)
            .ToListAsync();
    }

    public async Task<ReporteCorte> ObtenerReporteAsync(int corteId)
    {
        var corte = await contexto.CortesCaja
            .AsNoTracking()
            .Include(item => item.Usuario)
            .SingleOrDefaultAsync(item => item.Id == corteId)
            ?? throw new InvalidOperationException($"No se encontró el corte con Id {corteId}.");

        var ventasPeriodo = await contexto.Ventas
            .AsNoTracking()
            .Include(venta => venta.Detalles)
            .ThenInclude(detalle => detalle.Producto)
            .Where(venta => venta.FechaHora > corte.FechaApertura && venta.FechaHora <= corte.FechaCierre)
            .ToListAsync();

        var productosVendidos = ventasPeriodo
            .Where(venta => venta.Estado == EstadoVenta.Completada)
            .SelectMany(venta => venta.Detalles)
            .GroupBy(detalle => detalle.Producto.Nombre)
            .Select(grupo => new ResumenVentaProducto
            {
                NombreProducto = grupo.Key,
                Cantidad = grupo.Sum(detalle => detalle.Cantidad),
                Total = grupo.Sum(detalle => detalle.Subtotal)
            })
            .OrderBy(item => item.NombreProducto)
            .ToList();

        return new ReporteCorte
        {
            Corte = corte,
            NombreCajero = corte.Usuario.Nombre,
            ProductosVendidos = productosVendidos,
            VentasCanceladas = ventasPeriodo
                .Where(venta => venta.Estado == EstadoVenta.Cancelada)
                .OrderBy(venta => venta.FechaHora)
                .ToList()
        };
    }

    public async Task<CorteCaja?> ObtenerUltimoCorteAsync()
    {
        return await contexto.CortesCaja
            .AsNoTracking()
            .OrderByDescending(corte => corte.FechaCierre)
            .FirstOrDefaultAsync();
    }

    public async Task EliminarCorteAsync(int corteId, int usuarioId)
    {
        var administrador = await contexto.Usuarios
            .AsNoTracking()
            .AnyAsync(usuario => usuario.Id == usuarioId && usuario.Activo && usuario.Rol == RolUsuario.Administrador);
        if (!administrador)
        {
            throw new UnauthorizedAccessException("Solo un administrador activo puede eliminar cortes.");
        }

        var corte = await contexto.CortesCaja
            .SingleOrDefaultAsync(item => item.Id == corteId)
            ?? throw new InvalidOperationException($"No se encontró el corte con Id {corteId}.");
        var siguienteCorte = await contexto.CortesCaja
            .Where(item => item.FechaCierre > corte.FechaCierre)
            .OrderBy(item => item.FechaCierre)
            .FirstOrDefaultAsync();

        await using var transaccion = await contexto.Database.BeginTransactionAsync();
        if (siguienteCorte is not null)
        {
            siguienteCorte.FechaApertura = corte.FechaApertura;
            var ventasDelPeriodo = await contexto.Ventas
                .Where(venta => venta.Estado == EstadoVenta.Completada &&
                    venta.FechaHora > siguienteCorte.FechaApertura && venta.FechaHora <= siguienteCorte.FechaCierre)
                .Select(venta => venta.Total)
                .ToListAsync();
            siguienteCorte.TotalVendidoSistema = ventasDelPeriodo.Sum();
            siguienteCorte.Diferencia = siguienteCorte.TotalContadoFisico - siguienteCorte.TotalVendidoSistema;
        }

        contexto.CortesCaja.Remove(corte);
        await contexto.SaveChangesAsync();
        await transaccion.CommitAsync();

        var carpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BakeryPOS", "CortesPDF");
        var rutaPdf = Path.Combine(carpeta, $"Corte-{corteId}.pdf");
        if (File.Exists(rutaPdf))
        {
            File.Delete(rutaPdf);
        }
    }

    public async Task<CorteCaja> CerrarCorteAsync(int usuarioId, decimal totalContadoFisico, int? administradorAutorizadorId)
    {
        string? autorizadoPor = null;
        if (administradorAutorizadorId.HasValue)
        {
            var administrador = await contexto.Usuarios
                .AsNoTracking()
                .SingleOrDefaultAsync(usuario => usuario.Id == administradorAutorizadorId.Value &&
                    usuario.Activo && usuario.Rol == RolUsuario.Administrador)
                ?? throw new UnauthorizedAccessException("El administrador autorizador ya no está activo o no existe.");
            autorizadoPor = administrador.Nombre;
        }

        await using var transaccion = await contexto.Database.BeginTransactionAsync();

        var ultimoCorte = await contexto.CortesCaja
            .OrderByDescending(corte => corte.FechaCierre)
            .FirstOrDefaultAsync();

        var fechaApertura = ultimoCorte?.FechaCierre ?? DateTime.Today;
        var fechaCierre = DateTime.Now;
        var ventas = contexto.Ventas
            .Where(venta => venta.Estado == EstadoVenta.Completada &&
                venta.FechaHora > fechaApertura && venta.FechaHora <= fechaCierre);

        var importesVentas = await ventas
            .Select(venta => venta.Total)
            .ToListAsync();
        var totalSistema = importesVentas.Sum();

        var corte = new CorteCaja
        {
            FechaApertura = fechaApertura,
            FechaCierre = fechaCierre,
            UsuarioId = usuarioId,
            AutorizadoPor = autorizadoPor,
            TotalVendidoSistema = totalSistema,
            TotalContadoFisico = totalContadoFisico,
            Diferencia = totalContadoFisico - totalSistema
        };

        contexto.CortesCaja.Add(corte);
        await contexto.SaveChangesAsync();
        await transaccion.CommitAsync();

        return corte;
    }
}
