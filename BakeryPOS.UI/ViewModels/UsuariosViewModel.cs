using System.Collections.ObjectModel;
using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BakeryPOS.UI.ViewModels;

public partial class UsuariosViewModel(IUsuarioService usuarioService, IAuthService authService) : ObservableObject
{
    public ObservableCollection<Usuario> Usuarios { get; } = [];
    [ObservableProperty] private Usuario? usuarioSeleccionado;
    [ObservableProperty] private string nombre = string.Empty;
    [ObservableProperty] private string nombreUsuario = string.Empty;
    [ObservableProperty] private string contrasena = string.Empty;
    [ObservableProperty] private RolUsuario rol;
    [ObservableProperty] private bool activo = true;
    [ObservableProperty] private string mensaje = string.Empty;
    public Array Roles => Enum.GetValues<RolUsuario>();

    [RelayCommand]
    private async Task CargarAsync()
    {
        var usuarios = await usuarioService.ObtenerUsuariosAsync();
        Usuarios.Clear();
        foreach (var usuario in usuarios)
        {
            Usuarios.Add(usuario);
        }
    }

    partial void OnUsuarioSeleccionadoChanged(Usuario? value)
    {
        Nombre = value?.Nombre ?? string.Empty;
        NombreUsuario = value?.NombreUsuario ?? string.Empty;
        Rol = value?.Rol ?? RolUsuario.Cajero;
        Activo = value?.Activo ?? true;
        Contrasena = string.Empty;
        Mensaje = string.Empty;
    }

    [RelayCommand]
    private void Nuevo()
    {
        UsuarioSeleccionado = null;
        Nombre = string.Empty;
        NombreUsuario = string.Empty;
        Contrasena = string.Empty;
        Rol = RolUsuario.Cajero;
        Activo = true;
        Mensaje = string.Empty;
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        try
        {
            var usuario = new Usuario
            {
                Id = UsuarioSeleccionado?.Id ?? 0,
                Nombre = Nombre.Trim(),
                NombreUsuario = NombreUsuario.Trim(),
                Rol = Rol,
                Activo = Activo
            };
            var usuarioActualId = authService.UsuarioActual?.Id
                ?? throw new InvalidOperationException("No hay una sesión activa.");
            await usuarioService.GuardarUsuarioAsync(usuario, Contrasena, usuarioActualId);
            await CargarAsync();
            UsuarioSeleccionado = Usuarios.FirstOrDefault(item => item.Id == usuario.Id) ?? Usuarios.LastOrDefault();
            Contrasena = string.Empty;
            Mensaje = "Usuario guardado.";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Mensaje = ex.Message;
        }
    }

    [RelayCommand]
    private async Task EliminarODesactivarAsync()
    {
        if (UsuarioSeleccionado is null)
        {
            Mensaje = "Selecciona un usuario.";
            return;
        }

        try
        {
            var id = UsuarioSeleccionado.Id;
            var actualId = authService.UsuarioActual?.Id
                ?? throw new InvalidOperationException("No hay una sesión activa.");
            await usuarioService.EliminarODesactivarUsuarioAsync(id, actualId);
            await CargarAsync();
            UsuarioSeleccionado = null;
            Mensaje = "Usuario eliminado o desactivado según su historial.";
        }
        catch (InvalidOperationException ex)
        {
            Mensaje = ex.Message;
        }
    }
}
