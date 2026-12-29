using Domain.Entities;

namespace Application.Puertos.Salida;

// Lo que se necesita de la base de datos para los usuarios.
public interface IRepositorioUsuarios
{
    Task<Usuario?> ObtenerConRolAsync(int usuarioId);
    Task<Usuario?> ObtenerPorUsernameAsync(string username);
    Task<List<Usuario>> ListarAsync();
    Task<bool> ExisteUsernameAsync(string username);
    Task<bool> ExisteRolAsync(int rolId);
    Task CrearAsync(Usuario usuario);
    Task GuardarAsync();
    Task<int> ContarAdministradoresActivosAsync();
}