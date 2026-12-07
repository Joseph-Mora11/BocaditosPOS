using System.Windows;
using System.Windows.Controls;
using BakeryPOS.UI.ViewModels;

namespace BakeryPOS.UI.Views;

public partial class UsuariosView : UserControl
{
    private bool suscrito;

    public UsuariosView() => InitializeComponent();

    private async void UsuariosView_OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is UsuariosViewModel viewModel)
        {
            await viewModel.CargarCommand.ExecuteAsync(null);
            if (!suscrito)
            {
                viewModel.PropertyChanged += (_, args) =>
                {
                    if (args.PropertyName == nameof(UsuariosViewModel.UsuarioSeleccionado))
                    {
                        ContrasenaBox.Clear();
                    }
                };
                suscrito = true;
            }
        }
    }

    private void ContrasenaBox_OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is UsuariosViewModel viewModel && sender is PasswordBox passwordBox)
        {
            viewModel.Contrasena = passwordBox.Password;
        }
    }
}
