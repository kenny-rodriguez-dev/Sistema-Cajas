using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Backend.OpenApi;

// Agrega el botón Authorize a Swagger para poder enviar el token.
internal sealed class TransformadorSeguridadBearer(
    IAuthenticationSchemeProvider proveedorEsquemas) : IOpenApiDocumentTransformer
{
    public async Task TransformAsync(
        OpenApiDocument documento,
        OpenApiDocumentTransformerContext contexto,
        CancellationToken cancelacion)
    {
        var esquemas = await proveedorEsquemas.GetAllSchemesAsync();

        // Solo si la autenticación JWT está registrada.
        if (!esquemas.Any(e => e.Name == "Bearer"))
            return;

        documento.Components ??= new OpenApiComponents();
        documento.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            ["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                In = ParameterLocation.Header,
                BearerFormat = "JWT",
                Description = "Pega aquí el token que devuelve POST /api/auth/login"
            }
        };

        // Se agrega a cada endpoint. Sin esto el botón sale, pero no manda el token.
        foreach (var operacion in documento.Paths.Values.SelectMany(ruta => ruta.Operations))
        {
            operacion.Value.Security ??= [];
            operacion.Value.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", documento)] = []
            });
        }
    }
}