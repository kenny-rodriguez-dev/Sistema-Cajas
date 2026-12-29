using Application.Dtos;
using Application.Puertos.Entrada;
using Application.Puertos.Salida;
using Domain.Errores;

namespace Application.CasosDeUso;

// Datos de la pantalla de bienvenida y del dashboard.
public class ConsultaDashboard : IConsultaDashboard
{
    private readonly IRepositorioDashboard _dashboard;
    private readonly IRepositorioUsuarios _usuarios;
    private readonly TimeProvider _reloj;

    public ConsultaDashboard(IRepositorioDashboard dashboard, IRepositorioUsuarios usuarios, TimeProvider reloj)
    {
        _dashboard = dashboard;
        _usuarios = usuarios;
        _reloj = reloj;
    }

    public async Task<BienvenidaDto> BienvenidaAsync(int usuarioId, string rol)
    {
        var usuario = await _usuarios.ObtenerConRolAsync(usuarioId)
            ?? throw ReglaDeNegocioException.NoEncontrado("Usuario no encontrado");

        // El número significa algo distinto para cada rol.
        string descripcion = rol switch
        {
            "Cajero" => "Turnos que atendiste hoy",
            "Gestor" => "Turnos que asignaste y ya fueron atendidos hoy",
            _ => "Total de turnos atendidos hoy en el sistema"
        };

        return new BienvenidaDto
        {
            Username = usuario.Username,
            Rol = usuario.Rol.Nombre,
            Correo = usuario.Correo,
            MiembroDesde = usuario.FechaCreacion,
            TurnosAtendidosHoy = await _dashboard.ContarTurnosAtendidosHoyAsync(_reloj.Hoy(), rol, usuarioId),
            DescripcionTurnos = descripcion,
            // El gestor ve los usuarios pendientes de aprobar. Al cajero no le aplica.
            UsuariosPendientesAprobacion = rol is "Gestor" or "Administrador"
                ? await _dashboard.ContarPendientesAprobacionAsync()
                : null
        };
    }

    public async Task<DashboardDto> IndicadoresAsync(DateTime? desde, DateTime? hasta)
    {
        // Las fechas son opcionales. Si no vienen, se usa el día de hoy.
        var hoy = _reloj.Ahora().Date;

        var fechaDesde = desde?.Date ?? hoy;
        // Llevo la fecha final hasta las 23:59:59. Si no, los turnos de ese día
        // no entrarían en el filtro.
        var fechaHasta = (hasta?.Date ?? hoy).AddDays(1).AddTicks(-1);

        if (fechaDesde > fechaHasta)
            throw ReglaDeNegocioException.DatoInvalido("La fecha inicial no puede ser mayor que la final");

        return await _dashboard.ObtenerIndicadoresAsync(fechaDesde, fechaHasta);
    }
}

// Opciones del menú según el rol.
public class ConsultaMenu : IConsultaMenu
{
    private readonly IRepositorioMenu _menu;

    public ConsultaMenu(IRepositorioMenu menu) => _menu = menu;

    public Task<List<OpcionMenuDto>> ObtenerAsync(string rol) => _menu.ListarPorRolAsync(rol);
}
