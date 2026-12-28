using Microsoft.AspNetCore.Diagnostics;
using Domain.Errores;

namespace Backend.Errores;

// Convierte los errores en respuestas HTTP. Así los controladores no repiten
// los NotFound, Conflict, etc.
public class ManejadorDeErrores : IExceptionHandler
{
    private readonly ILogger<ManejadorDeErrores> _registro;

    public ManejadorDeErrores(ILogger<ManejadorDeErrores> registro) => _registro = registro;

    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception error, CancellationToken cancelar)
    {
        if (error is ReglaDeNegocioException regla)
        {
            contexto.Response.StatusCode = regla.Tipo switch
            {
                TipoDeError.DatoInvalido => StatusCodes.Status400BadRequest,
                TipoDeError.NoAutorizado => StatusCodes.Status401Unauthorized,
                TipoDeError.NoPermitido => StatusCodes.Status403Forbidden,
                TipoDeError.NoEncontrado => StatusCodes.Status404NotFound,
                TipoDeError.Conflicto => StatusCodes.Status409Conflict,
                TipoDeError.Bloqueado => StatusCodes.Status423Locked,
                _ => StatusCodes.Status400BadRequest
            };

            await contexto.Response.WriteAsJsonAsync(
                new { mensaje = regla.Message, detalle = regla.Detalle }, cancelar);
            return true;
        }

        // Error inesperado: el detalle queda en el registro y no se le muestra al usuario.
        _registro.LogError(error, "Error inesperado en {Ruta}", contexto.Request.Path);
        contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await contexto.Response.WriteAsJsonAsync(
            new { mensaje = "Ocurrió un error en el servidor. Intenta otra vez." }, cancelar);
        return true;
    }
}
