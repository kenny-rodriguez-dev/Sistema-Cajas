using Application.Dtos;

namespace Application.Puertos.Entrada;

// Los métodos que devuelven string entregan el mensaje para la pantalla.
public interface IGestionUsuarios
{
    Task<List<UsuarioListaDto>> ListarAsync();
    Task<UsuarioCreadoDto> CrearAsync(CrearUsuarioDto dto, int autorId, bool autorEsAdministrador);
    Task<string> AprobarAsync(int id, int administradorId);
    Task<string> ActualizarAsync(int id, ActualizarUsuarioDto dto);
    Task<string> CambiarEstadoAsync(int id, int administradorId);
    Task<string> DesbloquearAsync(int id);
    Task<string> CerrarSesionesAsync(int id);
    Task<ResultadoCargaDto> ImportarAsync(Stream archivo, string extension, int administradorId);
}
