namespace BakeryPOS.Core.Interfaces;

public interface INotaVentaPdfService
{
    Task<string> GenerarPdfAsync(int ventaId);
}
