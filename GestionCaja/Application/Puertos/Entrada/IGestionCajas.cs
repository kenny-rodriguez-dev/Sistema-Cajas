using Application.Dtos;

namespace Application.Puertos.Entrada;

// Lo que se puede hacer con las cajas.
public interface IGestionCajas
{
    Task<List<CajaDto>> ListarAsync();
    Task<string> AsignarCajeroAsync(int cajaId, int cajeroId);  // devuelve el mensaje para la pantalla
    Task QuitarCajeroAsync(int cajaId, int cajeroId);
    Task AbrirAsync(int cajaId, int cajeroId);
    Task CerrarAsync(int cajeroId);
    Task<MisCajasDto> ListarDeCajeroAsync(int cajeroId);
}
