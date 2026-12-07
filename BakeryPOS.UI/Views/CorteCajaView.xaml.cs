using System.Windows;
using System.Windows.Controls;
using BakeryPOS.UI.ViewModels;

namespace BakeryPOS.UI.Views;

public partial class CorteCajaView : UserControl
{
    public CorteCajaView() => InitializeComponent();

    private async void CorteCajaView_OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is CorteCajaViewModel viewModel)
        {
            viewModel.ConfigurarAutorizacionAdministrador(SolicitarAutorizacionAdministradorAsync);
            viewModel.ConfigurarConfirmacion(ConfirmarAccionAsync);
            await viewModel.CargarCommand.ExecuteAsync(null);
        }
    }

    private Task<(string NombreUsuario, string Contrasena)?> SolicitarAutorizacionAdministradorAsync()
    {
        var dialogo = new AutorizacionAdministradorView
        {
            Owner = Window.GetWindow(this)
        };
        var resultado = dialogo.ShowDialog() == true
            ? (dialogo.NombreUsuario, dialogo.Contrasena)
            : ((string NombreUsuario, string Contrasena)?)null;
        return Task.FromResult(resultado);
    }

    private Task<bool> ConfirmarAccionAsync(string mensaje)
    {
        return Task.FromResult(MessageBox.Show(
            Window.GetWindow(this), mensaje, "Confirmar eliminación", MessageBoxButton.YesNo,
            MessageBoxImage.Warning) == MessageBoxResult.Yes);
    }
}
