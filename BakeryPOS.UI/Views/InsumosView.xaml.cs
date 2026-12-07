using System.Windows;
using System.Windows.Controls;
using BakeryPOS.UI.ViewModels;

namespace BakeryPOS.UI.Views;

public partial class InsumosView : UserControl
{
    public InsumosView() => InitializeComponent();

    private async void InsumosView_OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is InsumosViewModel viewModel)
        {
            await viewModel.CargarCommand.ExecuteAsync(null);
        }
    }
}
