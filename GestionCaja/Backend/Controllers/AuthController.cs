using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Application.Dtos;
using Application.Puertos.Entrada;

namespace Backend.Controllers;

// Entrar, salir y recuperar la contraseña.
public class AuthController : ControladorBase
{
    private readonly IAutenticacion _autenticacion;

    public AuthController(IAutenticacion autenticacion) => _autenticacion = autenticacion;

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto) =>
        Ok(await _autenticacion.IniciarSesionAsync(dto));

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var jti = User.FindFirst("jti")?.Value;
        if (jti is not null) await _autenticacion.CerrarSesionAsync(jti);

        return Ok(new { mensaje = "Sesión cerrada" });
    }

    // Datos del usuario que está conectado.
    [HttpGet("yo")]
    [Authorize]
    public IActionResult Yo()
    {
        var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var username = User.FindFirst(ClaimTypes.Name)?.Value;
        var rol = User.FindFirst(ClaimTypes.Role)?.Value;
        return Ok(new { id, username, rol });
    }

    [HttpPost("recuperar")]
    [AllowAnonymous]
    public async Task<IActionResult> SolicitarRecuperacion(SolicitarRecuperacionDto dto)
    {
        await _autenticacion.SolicitarRecuperacionAsync(dto.Correo);

        // El mensaje es el mismo exista o no el correo.
        return Ok(new
        {
            mensaje = "Si el correo está registrado, recibirás instrucciones para restablecer tu contraseña."
        });
    }

    [HttpPost("restablecer")]
    [AllowAnonymous]
    public async Task<IActionResult> Restablecer(RestablecerPasswordDto dto)
    {
        await _autenticacion.RestablecerPasswordAsync(dto);
        return Ok(new { mensaje = "Contraseña actualizada. Ya puedes iniciar sesión." });
    }
}
