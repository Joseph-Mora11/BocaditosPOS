using BakeryPOS.Core.Entidades;

namespace BakeryPOS.Core.Interfaces;

public interface IInventarioService
{
    Task<IReadOnlyList<Insumo>> ObtenerInsumosAsync();
    Task GuardarInsumoAsync(Insumo insumo);
    Task RegistrarEntradaCompraAsync(int insumoId, decimal cantidad, string motivo);
    Task RegistrarMermaAsync(int insumoId, decimal cantidad, string motivo);
    Task RegistrarAjusteAsync(int insumoId, decimal diferencia, string motivo);
    Task<IReadOnlyList<Insumo>> ObtenerInsumosBajoMinimoAsync();
}
