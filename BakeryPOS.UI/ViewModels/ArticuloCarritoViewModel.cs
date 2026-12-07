using BakeryPOS.Core.Entidades;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BakeryPOS.UI.ViewModels;

public partial class ArticuloCarritoViewModel : ObservableObject
{
    public Producto Producto { get; }
    public string Nombre => Producto.Nombre;
    public decimal PrecioUnitario => Producto.PrecioVenta;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Subtotal))]
    private int cantidad;

    public decimal Subtotal => PrecioUnitario * Cantidad;

    public ArticuloCarritoViewModel(Producto producto)
    {
        Producto = producto;
        cantidad = 1;
    }
}
