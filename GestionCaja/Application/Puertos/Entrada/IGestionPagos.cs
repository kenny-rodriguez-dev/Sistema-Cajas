using Application.Dtos;

namespace Application.Puertos.Entrada;

// Lo que se puede hacer con los pagos.
public interface IGestionPagos
{
    Task<PagoRegistradoDto> RegistrarAsync(RegistrarPagoDto dto, int cajeroId);
    Task<List<PagoDto>> HistorialDeClienteAsync(int clienteId);
}
