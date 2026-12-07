using System.Windows;
using BakeryPOS.UI.ViewModels;

namespace BakeryPOS.UI.Views;

public partial class VentasDiaView : Window
{
    public VentasDiaView(PuntoVentaViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
