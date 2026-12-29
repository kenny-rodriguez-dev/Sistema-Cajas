using Application.Dtos;

namespace Application.Puertos.Entrada;

// Datos de la bienvenida y del dashboard.
public interface IConsultaDashboard
{
    Task<BienvenidaDto> BienvenidaAsync(int usuarioId, string rol);
    Task<DashboardDto> IndicadoresAsync(DateTime? desde, DateTime? hasta);
}

// Opciones del menú.
public interface IConsultaMenu
{
    Task<List<OpcionMenuDto>> ObtenerAsync(string rol);
}
