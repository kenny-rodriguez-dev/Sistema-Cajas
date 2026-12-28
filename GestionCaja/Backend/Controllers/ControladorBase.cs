using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Domain.Errores;

namespace Backend.Controllers;

// Lo que usan varios controladores.
[ApiController]
[Route("api/[controller]")]
public abstract class ControladorBase : ControllerBase
{
    private const long TamanoMaximo = 5 * 1024 * 1024;

    // El usuario y el rol salen del token. Si llegaran por la URL, cualquiera podría cambiarlos.
    protected int UsuarioActualId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
    protected string RolActual => User.FindFirst(ClaimTypes.Role)!.Value;

    // Revisa el archivo de una carga masiva y devuelve su extensión.
    protected static string RevisarArchivo(IFormFile? archivo)
    {
        if (archivo is null || archivo.Length == 0)
            throw ReglaDeNegocioException.DatoInvalido("Debes adjuntar un archivo");

        if (archivo.Length > TamanoMaximo)
            throw ReglaDeNegocioException.DatoInvalido("El archivo no puede superar 5 MB");

        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        if (extension is not (".xlsx" or ".csv"))
            throw ReglaDeNegocioException.DatoInvalido("Solo se aceptan archivos .xlsx o .csv");

        return extension;
    }
}
