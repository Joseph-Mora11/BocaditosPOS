using System.Windows;

namespace BakeryPOS.UI.Views;

public partial class AutorizacionAdministradorView : Window
{
    public string NombreUsuario => NombreUsuarioTextBox.Text.Trim();
    public string Contrasena => ContrasenaPasswordBox.Password;

    public AutorizacionAdministradorView()
    {
        InitializeComponent();
        Loaded += (_, _) => NombreUsuarioTextBox.Focus();
    }

    private void Autorizar_OnClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NombreUsuario) || string.IsNullOrEmpty(Contrasena))
        {
            MessageBox.Show(this, "Ingresa el usuario y la contraseña del administrador.",
                "Autorización requerida", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
    }
}
