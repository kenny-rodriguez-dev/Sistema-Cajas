using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Puertos.Entrada;

namespace Backend.Controllers;

// Menú lateral del usuario conectado.
[Authorize]
public class MenuController : ControladorBase
{
    private readonly IConsultaMenu _menu;

    public MenuController(IConsultaMenu menu) => _menu = menu;

    [HttpGet]
    public async Task<IActionResult> ObtenerMenu() => Ok(await _menu.ObtenerAsync(RolActual));
}
