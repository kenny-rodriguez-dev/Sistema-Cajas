using Domain.Entities;

namespace Application.Puertos.Salida;

// Guarda y busca las sesiones de los usuarios.
public interface IRepositorioSesiones
{
    Task CrearAsync(SesionUsuario sesion);
    Task<bool> EstaActivaAsync(string jti, DateTime ahora);
    Task<SesionUsuario?> ObtenerPorJtiAsync(string jti);
    Task<int> CerrarTodasDeUsuarioAsync(int usuarioId, DateTime ahora, string motivo);
    Task<Dictionary<int, int>> ContarActivasPorUsuarioAsync(DateTime ahora);
    Task GuardarAsync();
}