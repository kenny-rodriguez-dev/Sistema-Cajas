using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]

[Route("api/[controller]")]

public class PingController : ControllerBase
{
    [HttpGet]
    // Para comprobar que la API responde.
    public IActionResult Get()
    {
        return Ok(new
        {
            mensaje = "El backend está vivo",
            hora = DateTime.UtcNow
        });
    }
}
