using Application.Dtos;

namespace Application.Puertos.Salida;

// Números que se muestran en la bienvenida y en el dashboard.
public interface IRepositorioDashboard
{
    Task<DashboardDto> ObtenerIndicadoresAsync(DateTime desde, DateTime hasta);
    Task<int> ContarPendientesAprobacionAsync();
    Task<int> ContarTurnosAtendidosHoyAsync(DateOnly fecha, string rol, int usuarioId);
}