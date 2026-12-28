using Application.Dtos;

namespace Application.Puertos.Entrada;

public interface IGestionPagos
{
    Task<PagoRegistradoDto> RegistrarAsync(RegistrarPagoDto dto, int cajeroId);
    Task<List<PagoDto>> HistorialDeClienteAsync(int clienteId);
}
