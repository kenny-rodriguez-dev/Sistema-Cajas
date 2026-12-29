using Application.Dtos;

namespace Application.Puertos.Entrada;

// Lo que se puede hacer con los contratos.
public interface IGestionContratos
{
    Task<List<ServicioDto>> ListarServiciosAsync();
    Task<List<FormaPagoDto>> ListarFormasPagoAsync();
    Task<List<ContratoDto>> HistorialDeClienteAsync(int clienteId);
    Task<ContratoCreadoDto> ContratarAsync(CrearContratoDto dto, int cajeroId);
    Task<CambioServicioDto> CambiarServicioAsync(int contratoId, int nuevoServicioId, int cajeroId);
    Task CambiarFormaPagoAsync(int contratoId, int nuevaFormaPagoId);
    Task<DateTime> CancelarAsync(int contratoId);  // devuelve la nueva fecha fin
}
