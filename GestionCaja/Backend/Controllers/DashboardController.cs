using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Application.Dtos;
using Application.Interfaces;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IRepositorioDashboard _repositorio;
    private readonly IRepositorioUsuarios _repositorioUsuarios;

    public DashboardController(
        IRepositorioDashboard repositorio,
        IRepositorioUsuarios repositorioUsuarios)
    {
        _repositorio = repositorio;
        _repositorioUsuarios = repositorioUsuarios;
    }

    private int UsuarioActualId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    private string RolActual => User.FindFirst(ClaimTypes.Role)!.Value;

    [HttpGet("bienvenida")]
    public async Task<IActionResult> Bienvenida()
    {
        var usuario = await _repositorioUsuarios.ObtenerConRolAsync(UsuarioActualId);
        if (usuario is null)
            return NotFound(new { mensaje = "Usuario no encontrado" });

        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);

        int turnos = await _repositorio.ContarTurnosAtendidosHoyAsync(
            hoy, RolActual, UsuarioActualId);

        // El número significa algo distinto para cada rol.
        string descripcion = RolActual switch
        {
            "Cajero" => "Turnos que atendiste hoy",
            "Gestor" => "Turnos que asignaste y ya fueron atendidos hoy",
            _ => "Total de turnos atendidos hoy en el sistema"
        };

        int? pendientes = null;
        // El gestor ve los usuarios pendientes de aprobar. Al cajero no le aplica.
        if (RolActual == "Gestor" || RolActual == "Administrador")
            pendientes = await _repositorio.ContarPendientesAprobacionAsync();

        return Ok(new BienvenidaDto
        {
            Username = usuario.Username,
            Rol = usuario.Rol.Nombre,
            Correo = usuario.Correo,
            MiembroDesde = usuario.FechaCreacion,
            TurnosAtendidosHoy = turnos,
            DescripcionTurnos = descripcion,
            UsuariosPendientesAprobacion = pendientes
        });
    }

    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Indicadores(
        [FromQuery] DateTime? desde,
        [FromQuery] DateTime? hasta)
    {
        // Las fechas son opcionales. Si no vienen, se usa el día de hoy.
        var hoy = DateTime.UtcNow.Date;

        var fechaDesde = desde?.Date ?? hoy;
        // Llevo la fecha final hasta las 23:59:59. Si no, los turnos de ese día
        // no entrarían en el filtro.
        var fechaHasta = (hasta?.Date ?? hoy).AddDays(1).AddTicks(-1);

        if (fechaDesde > fechaHasta)
            return BadRequest(new { mensaje = "La fecha inicial no puede ser mayor que la final" });

        var indicadores = await _repositorio.ObtenerIndicadoresAsync(fechaDesde, fechaHasta);

        return Ok(indicadores);
    }
}