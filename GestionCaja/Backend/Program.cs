using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Application.Interfaces;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Backend.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi(opciones =>
{
    opciones.AddDocumentTransformer((documento, contexto, cancelacion) =>
    {
        documento.Info = new()
        {
            Title = "Gestión de Caja API",
            Version = "v1",
            Description = "API para la gestión de caja de una empresa de servicios de internet."
        };
        return Task.CompletedTask;
    });

    opciones.AddDocumentTransformer<TransformadorSeguridadBearer>();
});

builder.Services.AddDbContext<AppDbContext>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("BaseDeDatos")));

// Servicios
builder.Services.AddScoped<ServicioDeTokens>();
builder.Services.AddScoped<IServicioRecuperacion, ServicioRecuperacion>();
builder.Services.AddScoped<ILectorClientesArchivo, LectorClientesExcel>();
builder.Services.AddScoped<ILectorUsuariosArchivo, LectorUsuariosExcel>();

// Repositorios
builder.Services.AddScoped<IRepositorioClientes, RepositorioClientes>();
builder.Services.AddScoped<IRepositorioUsuarios, RepositorioUsuarios>();
builder.Services.AddScoped<IRepositorioCajas, RepositorioCajas>();
builder.Services.AddScoped<IRepositorioTurnos, RepositorioTurnos>();
builder.Services.AddScoped<IRepositorioContratos, RepositorioContratos>();
builder.Services.AddScoped<IRepositorioPagos, RepositorioPagos>();
builder.Services.AddScoped<IRepositorioDashboard, RepositorioDashboard>();
builder.Services.AddScoped<IRepositorioRecuperacion, RepositorioRecuperacion>();
builder.Services.AddScoped<IRepositorioSesiones, RepositorioSesiones>();

// Si no hay clave configurada, crea una nueva cada vez que arranca. Así nunca se usa
// una clave conocida. Al reiniciar la API, los usuarios tienen que volver a entrar.
if (string.IsNullOrWhiteSpace(builder.Configuration["Jwt:Clave"]))
    builder.Configuration["Jwt:Clave"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

// Autenticación con JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Clave"]!)),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Emisor"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audiencia"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        opciones.Events = new JwtBearerEvents
        {
            OnTokenValidated = async contexto =>
            {
                // Además de la firma y el vencimiento, reviso que la sesión siga abierta.
                var jti = contexto.Principal?.FindFirst("jti")?.Value;

                if (jti is null)
                {
                    contexto.Fail("El token no tiene identificador de sesión");
                    return;
                }

                var sesiones = contexto.HttpContext.RequestServices
                    .GetRequiredService<IRepositorioSesiones>();

                if (!await sesiones.EstaActivaAsync(jti, DateTime.UtcNow))
                    contexto.Fail("La sesión fue cerrada");
            }
        };
    });

builder.Services.AddAuthorization();

// CORS
var origenesPermitidos = builder.Configuration
    .GetSection("Cors:OrigenesPermitidos")
    .Get<string[]>() ?? [];

const string PoliticaCors = "PermitirFrontend";

builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy(PoliticaCors, politica =>
    {
        politica
            .WithOrigins(origenesPermitidos)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Aplica las migraciones y crea los datos de prueba.
// La base gratuita de Azure se duerme y tarda en despertar, por eso hago varios intentos.
for (var intento = 1; ; intento++)
{
    try
    {
        using var alcance = app.Services.CreateScope();
        var contexto = alcance.ServiceProvider.GetRequiredService<AppDbContext>();
        await contexto.Database.MigrateAsync();
        await SembradorDeDatos.SembrarAsync(contexto, app.Configuration.GetValue<bool>("Demo"));
        break;
    }
    catch (SqlException error) when (intento < 6)
    {
        Console.WriteLine($"La base de datos no responde (intento {intento}): {error.Message}");
        await Task.Delay(TimeSpan.FromSeconds(10));
    }
}

// Swagger solo en desarrollo, para no mostrar los endpoints en producción.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint("/openapi/v1.json", "Gestión de Caja API v1");

        opciones.DocumentTitle = "Gestión de Caja - API";

        // Guarda el token aunque se recargue la página.
        opciones.EnablePersistAuthorization();
    });
}

app.UseCors(PoliticaCors);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();