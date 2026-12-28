using Application.Dtos;

namespace Application.Puertos.Entrada;

public interface IConsultaDashboard
{
    Task<BienvenidaDto> BienvenidaAsync(int usuarioId, string rol);
    Task<DashboardDto> IndicadoresAsync(DateTime? desde, DateTime? hasta);
}

public interface IConsultaMenu
{
    Task<List<OpcionMenuDto>> ObtenerAsync(string rol);
}
