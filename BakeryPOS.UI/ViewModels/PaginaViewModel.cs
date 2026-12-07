namespace BakeryPOS.UI.ViewModels;

public sealed class PaginaViewModel(string titulo, string descripcion)
{
    public string Titulo { get; } = titulo;
    public string Descripcion { get; } = descripcion;
}
