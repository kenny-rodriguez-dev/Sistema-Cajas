using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TurnosController : ControllerBase
{
    private readonly IRepositorioTurnos _repositorio;
    private readonly IRepositorioCajas _repositorioCajas;

    public TurnosController(IRepositorioTurnos repositorio, IRepositorioCajas repositorioCajas)
    {
        _repositorio = repositorio;
        _repositorioCajas = repositorioCajas;
    }

    private int UsuarioActualId =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    [Authorize(Roles = "Gestor")]
    public async Task<IActionResult> Crear(CrearTurnoDto dto)
    {
        var caja = await _repositorioCajas.ObtenerAsync(dto.CajaId);
        if (caja is null)
            return NotFound(new { mensaje = "La caja no existe" });

        var tipo = await _repositorio.ObtenerTipoAsync(dto.TipoAtencionId);
        if (tipo is null)
            return NotFound(new { mensaje = "El tipo de atención no existe" });

        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);

        // El stored procedure devuelve el siguiente número.
        int numero = await _repositorio.SiguienteNumeroAsync(tipo.Id, hoy);

        // Código del turno: 2 letras y 4 números, por ejemplo AC0001.
        string codigo = $"{tipo.Codigo}{numero:D4}";

        var turno = new Turno
        {
            Codigo = codigo,
            TipoAtencionId = tipo.Id,
            CajaId = dto.CajaId,
            AsignadoPorUsuarioId = UsuarioActualId,
            Fecha = hoy,
            Estado = "PEN"
        };

        await _repositorio.CrearAsync(turno);

        return Ok(new { turno.Id, turno.Codigo, mensaje = $"Turno {codigo} generado" });
    }

    // Sin cajaId trae los turnos de todas las cajas.
    [HttpGet]
    public async Task<IActionResult> ListarDelDia([FromQuery] int? cajaId)
    {
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var turnos = await _repositorio.ListarDelDiaAsync(hoy, cajaId);

        return Ok(turnos.Select(t => new TurnoDto
        {
            Id = t.Id,
            Codigo = t.Codigo,
            TipoAtencion = t.TipoAtencion.Descripcion,
            Caja = t.Caja.Nombre,
            Estado = t.Estado,
            FechaHoraEmision = t.FechaHoraEmision,
            AtendidoPor = t.AtendidoPorUsuario?.Username
        }));
    }

    [HttpPost("{turnoId}/atender")]
    [Authorize(Roles = "Cajero")]
    public async Task<IActionResult> Atender(int turnoId)
    {
        var miSesion = await _repositorioCajas
            .ObtenerSesionAbiertaDeUsuarioAsync(UsuarioActualId);

        // Solo puede atender si tiene una caja abierta.
        if (miSesion is null)
            return Conflict(new
            {
                mensaje = "Debes abrir una sesión de caja antes de atender turnos"
            });

        var turno = await _repositorio.ObtenerPendienteAsync(turnoId);
        if (turno is null)
            return NotFound(new { mensaje = "El turno no existe o ya fue atendido" });

        if (turno.CajaId != miSesion.CajaId)
            return StatusCode(403, new
            {
                mensaje = "Ese turno pertenece a otra caja"
            });

        turno.Estado = "ATE";
        turno.AtendidoPorUsuarioId = UsuarioActualId;
        turno.FechaHoraAtencion = DateTime.UtcNow;

        await _repositorio.GuardarAsync();

        return Ok(new { mensaje = $"Turno {turno.Codigo} atendido" });
    }

    [HttpGet("tipos")]
    public async Task<IActionResult> ListarTipos()
    {
        var tipos = await _repositorio.ListarTiposAsync();
        return Ok(tipos.Select(t => new { t.Id, t.Codigo, t.Descripcion }));
    }

    [HttpPost("{turnoId}/cancelar")]
    [Authorize(Roles = "Gestor")]
    // Sirve cuando el cliente se va o el turno se creó por error.
    public async Task<IActionResult> Cancelar(int turnoId)
    {
        // Solo se cancelan los pendientes.
        var turno = await _repositorio.ObtenerPendienteAsync(turnoId);

        if (turno is null)
            return NotFound(new { mensaje = "El turno no existe o ya no está pendiente" });

        turno.Estado = "CAN";
        await _repositorio.GuardarAsync();

        // El número no se reutiliza: si se cancela el AC0005, sigue el AC0006.
        return Ok(new { mensaje = $"Turno {turno.Codigo} cancelado" });
    }
}