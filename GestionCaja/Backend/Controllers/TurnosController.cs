using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Dtos;
using Application.Puertos.Entrada;

namespace Backend.Controllers;

// Turnos: crear, atender y cancelar.
[Authorize]
public class TurnosController : ControladorBase
{
    private readonly IGestionTurnos _turnos;

    public TurnosController(IGestionTurnos turnos) => _turnos = turnos;

    [HttpPost]
    [Authorize(Roles = "Gestor")]
    public async Task<IActionResult> Crear(CrearTurnoDto dto) =>
        Ok(await _turnos.CrearAsync(dto, UsuarioActualId));

    // Sin cajaId trae los turnos de todas las cajas.
    [HttpGet]
    public async Task<IActionResult> ListarDelDia([FromQuery] int? cajaId) =>
        Ok(await _turnos.ListarDelDiaAsync(cajaId));

    [HttpPost("{turnoId}/atender")]
    [Authorize(Roles = "Cajero")]
    public async Task<IActionResult> Atender(int turnoId)
    {
        var codigo = await _turnos.AtenderAsync(turnoId, UsuarioActualId);
        return Ok(new { mensaje = $"Turno {codigo} atendido" });
    }

    [HttpGet("tipos")]
    public async Task<IActionResult> ListarTipos() => Ok(await _turnos.ListarTiposAsync());

    [HttpPost("{turnoId}/cancelar")]
    [Authorize(Roles = "Gestor")]
    public async Task<IActionResult> Cancelar(int turnoId)
    {
        var codigo = await _turnos.CancelarAsync(turnoId);
        return Ok(new { mensaje = $"Turno {codigo} cancelado" });
    }
}
