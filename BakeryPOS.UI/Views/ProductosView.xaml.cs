using System.Windows;
using System.Windows.Controls;
using BakeryPOS.UI.ViewModels;

namespace BakeryPOS.UI.Views;

public partial class ProductosView : UserControl
{
    public ProductosView() => InitializeComponent();

    private async void ProductosView_OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is ProductosViewModel viewModel)
        {
            await viewModel.CargarCommand.ExecuteAsync(null);
        }
    }
}
