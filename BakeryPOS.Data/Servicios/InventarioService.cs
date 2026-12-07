using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BakeryPOS.Data.Servicios;

public class InventarioService(AppDbContext contexto) : IInventarioService
{
    public async Task<IReadOnlyList<Insumo>> ObtenerInsumosAsync()
    {
        return await contexto.Insumos
            .AsNoTracking()
            .OrderBy(insumo => insumo.Nombre)
            .ToListAsync();
    }

    public async Task GuardarInsumoAsync(Insumo insumo)
    {
        ArgumentNullException.ThrowIfNull(insumo);
        ArgumentException.ThrowIfNullOrWhiteSpace(insumo.Nombre);
        if (insumo.StockActual < 0 || insumo.StockMinimo < 0 || insumo.CostoUnitario < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(insumo), "Las existencias, el mínimo y el costo no pueden ser negativos.");
        }

        if (insumo.Id == 0)
        {
            contexto.Insumos.Add(insumo);
        }
        else
        {
            var existente = await contexto.Insumos.SingleOrDefaultAsync(item => item.Id == insumo.Id)
                ?? throw new InvalidOperationException($"No se encontró el insumo con Id {insumo.Id}.");
            existente.Nombre = insumo.Nombre.Trim();
            existente.UnidadMedida = insumo.UnidadMedida;
            existente.StockActual = insumo.StockActual;
            existente.StockMinimo = insumo.StockMinimo;
            existente.CostoUnitario = insumo.CostoUnitario;
        }

        await contexto.SaveChangesAsync();
    }

    public async Task RegistrarEntradaCompraAsync(int insumoId, decimal cantidad, string motivo)
    {
        ValidarCantidadPositiva(cantidad);
        ValidarMotivo(motivo);
        var insumo = await ObtenerInsumoAsync(insumoId);
        insumo.StockActual += cantidad;
        AgregarMovimiento(insumo, TipoMovimiento.EntradaCompra, cantidad, motivo);
        await contexto.SaveChangesAsync();
    }

    public async Task RegistrarMermaAsync(int insumoId, decimal cantidad, string motivo)
    {
        ValidarCantidadPositiva(cantidad);
        ValidarMotivo(motivo);
        var insumo = await ObtenerInsumoAsync(insumoId);
        insumo.StockActual -= cantidad;
        AgregarMovimiento(insumo, TipoMovimiento.Merma, cantidad, motivo);
        await contexto.SaveChangesAsync();
    }

    public async Task RegistrarAjusteAsync(int insumoId, decimal diferencia, string motivo)
    {
        if (diferencia == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(diferencia), "El ajuste debe modificar el inventario.");
        }

        ValidarMotivo(motivo);
        var insumo = await ObtenerInsumoAsync(insumoId);
        insumo.StockActual += diferencia;
        AgregarMovimiento(insumo, TipoMovimiento.Ajuste, diferencia, motivo);
        await contexto.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Insumo>> ObtenerInsumosBajoMinimoAsync()
    {
        return await contexto.Insumos
            .AsNoTracking()
            .Where(insumo => insumo.StockActual <= insumo.StockMinimo)
            .OrderBy(insumo => insumo.Nombre)
            .ToListAsync();
    }

    private async Task<Insumo> ObtenerInsumoAsync(int insumoId)
    {
        return await contexto.Insumos
            .SingleOrDefaultAsync(insumo => insumo.Id == insumoId)
            ?? throw new InvalidOperationException($"No se encontró el insumo con Id {insumoId}.");
    }

    private void AgregarMovimiento(Insumo insumo, TipoMovimiento tipo, decimal cantidad, string motivo)
    {
        contexto.MovimientosInventario.Add(new MovimientoInventario
        {
            Insumo = insumo,
            TipoMovimiento = tipo,
            Cantidad = cantidad,
            FechaHora = DateTime.Now,
            Motivo = motivo
        });
    }

    private static void ValidarCantidadPositiva(decimal cantidad)
    {
        if (cantidad <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser mayor que cero.");
        }
    }

    private static void ValidarMotivo(string motivo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(motivo);
    }
}
