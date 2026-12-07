using BakeryPOS.Core.Entidades;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BakeryPOS.UI.ViewModels;

public partial class ItemRecetaViewModel : ObservableObject
{
    public Insumo Insumo { get; }
    public string NombreInsumo => Insumo.Nombre;
    public string Unidad => Insumo.UnidadMedida.ToString();

    [ObservableProperty]
    private decimal cantidadRequerida;

    public ItemRecetaViewModel(Insumo insumo, decimal cantidadRequerida)
    {
        Insumo = insumo;
        this.cantidadRequerida = cantidadRequerida;
    }
}
