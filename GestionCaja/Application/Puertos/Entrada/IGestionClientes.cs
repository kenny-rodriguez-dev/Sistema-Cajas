using Application.Dtos;

namespace Application.Puertos.Entrada;

// Lo que se puede hacer con los clientes.
public interface IGestionClientes
{
    Task<List<ClienteDto>> ListarAsync(bool incluirInactivos);
    Task<ClienteDto> BuscarAsync(string? identificacion);
    Task<ClienteDto> ObtenerAsync(int id);
    Task<int> CrearAsync(CrearClienteDto dto);
    Task ActualizarAsync(int id, ActualizarClienteDto dto);
    Task<bool> CambiarEstadoAsync(int id);  // true si quedó activo
    Task<ResultadoCargaDto> ImportarAsync(Stream archivo, string extension);
}
