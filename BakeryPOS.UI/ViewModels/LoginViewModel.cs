using BakeryPOS.Core.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BakeryPOS.UI.ViewModels;

public partial class LoginViewModel(IAuthService authService) : ObservableObject
{
    [ObservableProperty]
    private string nombreUsuario = string.Empty;

    [ObservableProperty]
    private string contrasena = string.Empty;

    [ObservableProperty]
    private string mensajeError = string.Empty;

    public event Action? InicioSesionCorrecto;

    [RelayCommand]
    private async Task IniciarSesionAsync()
    {
        MensajeError = string.Empty;

        if (await authService.ValidarCredencialesAsync(NombreUsuario, Contrasena))
        {
            Contrasena = string.Empty;
            InicioSesionCorrecto?.Invoke();
            return;
        }

        MensajeError = "El usuario o la contraseña no son válidos.";
    }
}
