using BakeryPOS.Core.Entidades;

namespace BakeryPOS.Core.Interfaces;

public interface IAuthService
{
    Usuario? UsuarioActual { get; }
    Task<bool> ValidarCredencialesAsync(string nombreUsuario, string contrasena);
    Task<Usuario?> ValidarAdministradorAsync(string nombreUsuario, string contrasena);
    void CerrarSesion();
}
