using BakeryPOS.Core.Entidades;

namespace BakeryPOS.Core.Interfaces;

public interface IUsuarioService
{
    Task<IReadOnlyList<Usuario>> ObtenerUsuariosAsync();
    Task GuardarUsuarioAsync(Usuario usuario, string? nuevaContrasena, int usuarioActualId);
    Task EliminarODesactivarUsuarioAsync(int usuarioId, int usuarioActualId);
}
