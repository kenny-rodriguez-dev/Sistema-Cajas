using Application.Dtos;

namespace Application.Puertos.Entrada;

public interface IGestionTurnos
{
    Task<TurnoCreadoDto> CrearAsync(CrearTurnoDto dto, int gestorId);
    Task<List<TurnoDto>> ListarDelDiaAsync(int? cajaId);
    Task<string> AtenderAsync(int turnoId, int cajeroId);  // devuelve el código del turno
    Task<string> CancelarAsync(int turnoId);
    Task<List<TipoAtencionDto>> ListarTiposAsync();
}
