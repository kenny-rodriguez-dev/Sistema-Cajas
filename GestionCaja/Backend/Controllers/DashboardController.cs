using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Puertos.Entrada;

namespace Backend.Controllers;

// Datos de la bienvenida y del dashboard.
[Authorize]
public class DashboardController : ControladorBase
{
    private readonly IConsultaDashboard _dashboard;

    public DashboardController(IConsultaDashboard dashboard) => _dashboard = dashboard;

    [HttpGet("bienvenida")]
    public async Task<IActionResult> Bienvenida() =>
        Ok(await _dashboard.BienvenidaAsync(UsuarioActualId, RolActual));

    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Indicadores([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta) =>
        Ok(await _dashboard.IndicadoresAsync(desde, hasta));
}
