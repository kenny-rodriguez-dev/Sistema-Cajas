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
public class CajasController : ControllerBase
{
    private readonly IRepositorioCajas _repositorio;

    public CajasController(IRepositorioCajas repositorio) => _repositorio = repositorio;

    private int UsuarioActualId =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    [Authorize(Roles = "Gestor,Administrador")]
    public async Task<IActionResult> Listar()
    {
        var cajas = await _repositorio.ListarConDetalleAsync();

        return Ok(cajas.Select(c => new CajaDto
        {
            Id = c.Id,
            Nombre = c.Nombre,
            // El Id del cajero se usa en el botón de quitar.
            CajerosAsignados = c.Asignaciones
                .Select(a => new CajeroAsignadoDto
                {
                    Id = a.UsuarioId,
                    Username = a.Usuario.Username
                })
                .ToList(),
            OcupadaPor = c.Sesiones.FirstOrDefault()?.Usuario.Username
        }));
    }

    [HttpPost("{cajaId}/asignaciones")]
    [Authorize(Roles = "Gestor")]
    public async Task<IActionResult> AsignarCajero(int cajaId, AsignarCajeroDto dto)
    {
        var caja = await _repositorio.ObtenerAsync(cajaId);
        if (caja is null)
            return NotFound(new { mensaje = "La caja no existe" });

        var usuario = await _repositorio.ObtenerUsuarioAsync(dto.UsuarioId);
        if (usuario is null)
            return NotFound(new { mensaje = "El usuario no existe" });

        if (usuario.Rol.Nombre != "Cajero")
            return BadRequest(new { mensaje = "Solo se pueden asignar usuarios con rol Cajero" });

        if (await _repositorio.EstaAsignadoAsync(cajaId, dto.UsuarioId))
            return Conflict(new { mensaje = "Ese cajero ya está asignado a esta caja" });

        int asignados = await _repositorio.ContarAsignadosAsync(cajaId);
        if (asignados >= 2)
            return Conflict(new { mensaje = "Esta caja ya tiene el máximo de 2 cajeros asignados" });

        await _repositorio.AsignarAsync(new AsignacionCaja
        {
            CajaId = cajaId,
            UsuarioId = dto.UsuarioId
        });

        return Ok(new { mensaje = $"{usuario.Username} asignado a {caja.Nombre}" });
    }

    [HttpDelete("{cajaId}/asignaciones/{usuarioId}")]
    [Authorize(Roles = "Gestor")]
    public async Task<IActionResult> QuitarCajero(int cajaId, int usuarioId)
    {
        if (!await _repositorio.EstaAsignadoAsync(cajaId, usuarioId))
            return NotFound(new { mensaje = "Ese cajero no está asignado a esta caja" });

        var sesion = await _repositorio.ObtenerSesionAbiertaDeUsuarioAsync(usuarioId);

        // Si el cajero tiene la caja abierta, primero tiene que cerrarla.
        // Si no, se quedaría con una sesión abierta en una caja que ya no ve.
        if (sesion is not null && sesion.CajaId == cajaId)
            return Conflict(new
            {
                mensaje = "No se puede quitar: el cajero tiene esta caja abierta en este momento"
            });

        await _repositorio.QuitarAsignacionAsync(cajaId, usuarioId);

        return Ok(new { mensaje = "Cajero quitado de la caja" });
    }

    [HttpPost("{cajaId}/abrir")]
    [Authorize(Roles = "Cajero")]
    public async Task<IActionResult> AbrirSesion(int cajaId)
    {
        int miId = UsuarioActualId;

        if (!await _repositorio.EstaAsignadoAsync(cajaId, miId))
            return StatusCode(403, new { mensaje = "No estás asignado a esta caja" });

        var miSesionAbierta = await _repositorio.ObtenerSesionAbiertaDeUsuarioAsync(miId);
        if (miSesionAbierta is not null)
            return Conflict(new
            {
                mensaje = $"Ya tienes una sesión abierta en la caja {miSesionAbierta.CajaId}"
            });

        if (await _repositorio.HaySesionAbiertaEnCajaAsync(cajaId))
            return Conflict(new { mensaje = "Otro cajero está operando esta caja" });

        bool abrio = await _repositorio.AbrirSesionAsync(new SesionCaja
        {
            CajaId = cajaId,
            UsuarioId = miId
        });

        if (!abrio)
            return Conflict(new { mensaje = "Otro cajero acaba de tomar esta caja" });

        return Ok(new { mensaje = "Sesión abierta" });
    }

    [HttpPost("cerrar")]
    [Authorize(Roles = "Cajero")]
    public async Task<IActionResult> CerrarSesion()
    {
        var sesion = await _repositorio.ObtenerSesionAbiertaDeUsuarioAsync(UsuarioActualId);

        if (sesion is null)
            return NotFound(new { mensaje = "No tienes ninguna sesión abierta" });

        await _repositorio.CerrarSesionAsync(sesion);

        return Ok(new { mensaje = "Sesión cerrada" });
    }

    [HttpGet("mis-cajas")]
    [Authorize(Roles = "Cajero")]
    public async Task<IActionResult> MisCajas()
    {
        int miId = UsuarioActualId;
        var cajas = await _repositorio.ListarDeCajeroAsync(miId);
        var miSesion = await _repositorio.ObtenerSesionAbiertaDeUsuarioAsync(miId);

        return Ok(new
        {
            miSesionCajaId = miSesion?.CajaId,
            cajas = cajas.Select(c => new
            {
                c.Id,
                c.Nombre,
                OcupadaPor = c.Sesiones.FirstOrDefault()?.Usuario.Username,
                EsMia = miSesion != null && miSesion.CajaId == c.Id
            })
        });
    }
}