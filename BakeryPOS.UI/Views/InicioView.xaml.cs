using System.Windows;
using System.Windows.Controls;
using BakeryPOS.UI.ViewModels;

namespace BakeryPOS.UI.Views;

public partial class InicioView : UserControl
{
    public InicioView() => InitializeComponent();

    private async void InicioView_OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is InicioViewModel viewModel)
        {
            await viewModel.CargarCommand.ExecuteAsync(null);
        }
    }
}
