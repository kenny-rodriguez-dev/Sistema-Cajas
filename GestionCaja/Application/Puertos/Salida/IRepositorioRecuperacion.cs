using Domain.Entities;

namespace Application.Puertos.Salida;

// Guarda y busca los tokens para cambiar la contraseña.
public interface IRepositorioRecuperacion
{
    Task<Usuario?> BuscarPorCorreoAsync(string correo);
    Task InvalidarTokensDeUsuarioAsync(int usuarioId);
    Task CrearTokenAsync(TokenRecuperacion token);
    Task<List<TokenRecuperacion>> ObtenerTokensVigentesAsync();
    Task GuardarAsync();
}