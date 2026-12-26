using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Infrastructure.Data;
using Application.Dtos;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MenuController : ControllerBase
{
    private readonly AppDbContext _contexto;

    public MenuController(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerMenu()
    {
        // El rol sale del token. Si llegara por la URL, cualquiera podría cambiarlo.
        var nombreRol = User.FindFirst(ClaimTypes.Role)?.Value;

        if (string.IsNullOrEmpty(nombreRol))
            return Forbid();

        var opciones = await _contexto.OpcionesMenuRoles
            .Where(x => x.Rol.Nombre == nombreRol && x.OpcionMenu.Activo)
            .OrderBy(x => x.OpcionMenu.Orden)
            .Select(x => new OpcionMenuDto
            {
                Etiqueta = x.OpcionMenu.Etiqueta,
                Ruta = x.OpcionMenu.Ruta
            })
            .ToListAsync();

        return Ok(opciones);
    }
}