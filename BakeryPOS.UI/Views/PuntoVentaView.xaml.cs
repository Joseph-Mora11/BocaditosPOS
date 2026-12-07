using System.Windows;
using System.Windows.Controls;
using BakeryPOS.UI.ViewModels;

namespace BakeryPOS.UI.Views;

public partial class PuntoVentaView : UserControl
{
    public PuntoVentaView()
    {
        InitializeComponent();
    }

    private async void PuntoVentaView_OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is not PuntoVentaViewModel viewModel)
        {
            return;
        }

        viewModel.ConfigurarDialogoCobro(MostrarDialogoCobroAsync);
        viewModel.ConfigurarConfirmacion(ConfirmarAccionAsync);
        viewModel.ConfigurarDialogoVentas(MostrarDialogoVentasAsync);
        await viewModel.CargarProductosCommand.ExecuteAsync(null);
        BusquedaBox.Focus();
    }

    private Task<(decimal MontoRecibido, bool GenerarNotaPdf)?> MostrarDialogoCobroAsync(decimal total)
    {
        var dialogo = new CobroView(total)
        {
            Owner = Window.GetWindow(this)
        };

        var resultado = dialogo.ShowDialog() == true
            ? (dialogo.MontoRecibido, dialogo.GenerarNotaPdf)
            : ((decimal MontoRecibido, bool GenerarNotaPdf)?)null;
        return Task.FromResult(resultado);
    }

    private Task<bool> ConfirmarAccionAsync(string mensaje)
    {
        return Task.FromResult(MessageBox.Show(
            Window.GetWindow(this), mensaje, "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes);
    }

    private Task MostrarDialogoVentasAsync()
    {
        var dialogo = new VentasDiaView((PuntoVentaViewModel)DataContext)
        {
            Owner = Window.GetWindow(this)
        };
        dialogo.ShowDialog();
        return Task.CompletedTask;
    }
}
