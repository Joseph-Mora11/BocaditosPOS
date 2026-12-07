using BakeryPOS.Core.Entidades;

namespace BakeryPOS.Core.Interfaces;

public interface ICortePdfService
{
    Task<string> GenerarPdfAsync(int corteId);
}
