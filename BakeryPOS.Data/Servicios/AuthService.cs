using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BakeryPOS.Data.Servicios;

public class AuthService(AppDbContext contexto) : IAuthService
{
    public Usuario? UsuarioActual { get; private set; }

    public async Task<bool> ValidarCredencialesAsync(string nombreUsuario, string contrasena)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombreUsuario);
        ArgumentNullException.ThrowIfNull(contrasena);

        var usuario = await contexto.Usuarios
            .AsNoTracking()
            .SingleOrDefaultAsync(usuario => usuario.NombreUsuario == nombreUsuario && usuario.Activo);

        if (usuario is null || !HashContrasena.Verificar(contrasena, usuario.PasswordHash))
        {
            UsuarioActual = null;
            return false;
        }

        usuario.PasswordHash = string.Empty;
        UsuarioActual = usuario;
        return true;
    }

    public async Task<Usuario?> ValidarAdministradorAsync(string nombreUsuario, string contrasena)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nombreUsuario);
        ArgumentNullException.ThrowIfNull(contrasena);

        var administrador = await contexto.Usuarios
            .AsNoTracking()
            .SingleOrDefaultAsync(usuario => usuario.NombreUsuario == nombreUsuario &&
                usuario.Activo && usuario.Rol == RolUsuario.Administrador);

        if (administrador is null || !HashContrasena.Verificar(contrasena, administrador.PasswordHash))
        {
            return null;
        }

        administrador.PasswordHash = string.Empty;
        return administrador;
    }

    public void CerrarSesion()
    {
        UsuarioActual = null;
    }

    }
