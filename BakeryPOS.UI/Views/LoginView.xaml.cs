using System.Windows;
using System.Windows.Controls;
using BakeryPOS.UI.ViewModels;

namespace BakeryPOS.UI.Views;

public partial class LoginView : Window
{
    public event Action? SesionIniciada;

    public LoginView(LoginViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
        viewModel.InicioSesionCorrecto += CerrarLogin;
    }

    private void ContrasenaBox_OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel viewModel && sender is PasswordBox passwordBox)
        {
            viewModel.Contrasena = passwordBox.Password;
        }
    }

    private void CerrarLogin()
    {
        SesionIniciada?.Invoke();
        DialogResult = true;
    }
}
