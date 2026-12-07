using BakeryPOS.Core.Entidades;
using BakeryPOS.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BakeryPOS.Data.Servicios;

public class UsuarioService(AppDbContext contexto) : IUsuarioService
{
    public async Task<IReadOnlyList<Usuario>> ObtenerUsuariosAsync()
    {
        return await contexto.Usuarios
            .AsNoTracking()
            .OrderBy(usuario => usuario.Nombre)
            .ToListAsync();
    }

    public async Task GuardarUsuarioAsync(Usuario usuario, string? nuevaContrasena, int usuarioActualId)
    {
        ArgumentNullException.ThrowIfNull(usuario);
        if (usuario.Id == usuarioActualId && !usuario.Activo)
        {
            throw new InvalidOperationException("No puedes desactivar tu propio usuario.");
        }
        ArgumentException.ThrowIfNullOrWhiteSpace(usuario.Nombre);
        ArgumentException.ThrowIfNullOrWhiteSpace(usuario.NombreUsuario);

        if (usuario.Id == 0 && string.IsNullOrWhiteSpace(nuevaContrasena))
        {
            throw new InvalidOperationException("La contraseña es obligatoria para un usuario nuevo.");
        }

        var nombreUsuarioDuplicado = await contexto.Usuarios.AnyAsync(otro =>
            otro.NombreUsuario == usuario.NombreUsuario && otro.Id != usuario.Id);
        if (nombreUsuarioDuplicado)
        {
            throw new InvalidOperationException("Ese nombre de usuario ya está registrado.");
        }

        Usuario existente;
        if (usuario.Id == 0)
        {
            existente = new Usuario();
            contexto.Usuarios.Add(existente);
        }
        else
        {
            existente = await contexto.Usuarios.SingleOrDefaultAsync(otro => otro.Id == usuario.Id)
                ?? throw new InvalidOperationException($"No se encontró el usuario con Id {usuario.Id}.");
        }

        existente.Nombre = usuario.Nombre.Trim();
        existente.NombreUsuario = usuario.NombreUsuario.Trim();
        existente.Rol = usuario.Rol;
        existente.Activo = usuario.Activo;
        if (!string.IsNullOrWhiteSpace(nuevaContrasena))
        {
            existente.PasswordHash = HashContrasena.Crear(nuevaContrasena);
        }

        await contexto.SaveChangesAsync();
        usuario.Id = existente.Id;
    }

    public async Task EliminarODesactivarUsuarioAsync(int usuarioId, int usuarioActualId)
    {
        if (usuarioId == usuarioActualId)
        {
            throw new InvalidOperationException("No puedes desactivar ni eliminar tu propio usuario.");
        }

        var usuario = await contexto.Usuarios.SingleOrDefaultAsync(item => item.Id == usuarioId)
            ?? throw new InvalidOperationException($"No se encontró el usuario con Id {usuarioId}.");
        var tieneVentas = await contexto.Ventas.AnyAsync(venta => venta.UsuarioId == usuarioId);
        var tieneCortes = await contexto.CortesCaja.AnyAsync(corte => corte.UsuarioId == usuarioId);

        if (tieneVentas || tieneCortes)
        {
            usuario.Activo = false;
        }
        else
        {
            contexto.Usuarios.Remove(usuario);
        }

        await contexto.SaveChangesAsync();
    }
}
