using BakeryPOS.Core.Entidades;

namespace BakeryPOS.Core.Interfaces;

public interface ICorteService
{
    Task<IReadOnlyList<CorteCaja>> ObtenerHistorialAsync();
    Task<ReporteCorte> ObtenerReporteAsync(int corteId);
    Task<CorteCaja?> ObtenerUltimoCorteAsync();
    Task<CorteCaja> CerrarCorteAsync(int usuarioId, decimal totalContadoFisico, int? administradorAutorizadorId);
    Task EliminarCorteAsync(int corteId, int usuarioId);
}
