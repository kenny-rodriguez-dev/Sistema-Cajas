using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Dtos;
using Application.Puertos.Entrada;

namespace Backend.Controllers;

// Cajas: asignar cajeros, abrir y cerrar.
[Authorize]
public class CajasController : ControladorBase
{
    private readonly IGestionCajas _cajas;

    public CajasController(IGestionCajas cajas) => _cajas = cajas;

    [HttpGet]
    [Authorize(Roles = "Gestor,Administrador")]
    public async Task<IActionResult> Listar() => Ok(await _cajas.ListarAsync());

    [HttpPost("{cajaId}/asignaciones")]
    [Authorize(Roles = "Gestor")]
    public async Task<IActionResult> AsignarCajero(int cajaId, AsignarCajeroDto dto) =>
        Ok(new { mensaje = await _cajas.AsignarCajeroAsync(cajaId, dto.UsuarioId) });

    [HttpDelete("{cajaId}/asignaciones/{usuarioId}")]
    [Authorize(Roles = "Gestor")]
    public async Task<IActionResult> QuitarCajero(int cajaId, int usuarioId)
    {
        await _cajas.QuitarCajeroAsync(cajaId, usuarioId);
        return Ok(new { mensaje = "Cajero quitado de la caja" });
    }

    [HttpPost("{cajaId}/abrir")]
    [Authorize(Roles = "Cajero")]
    public async Task<IActionResult> AbrirSesion(int cajaId)
    {
        await _cajas.AbrirAsync(cajaId, UsuarioActualId);
        return Ok(new { mensaje = "Sesión abierta" });
    }

    [HttpPost("cerrar")]
    [Authorize(Roles = "Cajero")]
    public async Task<IActionResult> CerrarSesion()
    {
        await _cajas.CerrarAsync(UsuarioActualId);
        return Ok(new { mensaje = "Sesión cerrada" });
    }

    [HttpGet("mis-cajas")]
    [Authorize(Roles = "Cajero")]
    public async Task<IActionResult> MisCajas() => Ok(await _cajas.ListarDeCajeroAsync(UsuarioActualId));
}
