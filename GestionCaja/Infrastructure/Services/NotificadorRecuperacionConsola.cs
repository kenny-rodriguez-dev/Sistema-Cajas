using Microsoft.Extensions.Configuration;
using Application.Puertos.Salida;
using Domain.Entities;

namespace Infrastructure.Services;

// Escribe el enlace en la consola del backend, porque todavía no hay un correo conectado.
public class NotificadorRecuperacionConsola : INotificadorRecuperacion
{
    private readonly IConfiguration _configuracion;

    public NotificadorRecuperacionConsola(IConfiguration configuracion) => _configuracion = configuracion;

    public Task EnviarEnlaceAsync(Usuario usuario, string token, DateTime expira)
    {
        var urlFrontend = _configuracion["FrontendUrl"] ?? "http://localhost:3000";

        Console.WriteLine("════════════════════════════════════════════");
        Console.WriteLine($"  RECUPERACIÓN para {usuario.Username} ({usuario.Correo})");
        Console.WriteLine($"  Enlace: {urlFrontend}/restablecer?token={token}");
        Console.WriteLine($"  Expira: {expira:HH:mm:ss} UTC");
        Console.WriteLine("════════════════════════════════════════════");

        return Task.CompletedTask;
    }
}
