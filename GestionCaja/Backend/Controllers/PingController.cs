using Microsoft.AspNetCore.Mvc;
using Infrastructure.Data;

namespace Backend.Controllers;

// Para comprobar que la API responde y si la base de datos ya está lista.
public class PingController : ControladorBase
{
    [HttpGet]
    public IActionResult Get([FromServices] PreparacionDeLaBase preparacion) => Ok(new
    {
        mensaje = "El backend está vivo",
        baseDeDatosLista = preparacion.Lista.IsCompletedSuccessfully,
        hora = DateTime.UtcNow
    });
}
