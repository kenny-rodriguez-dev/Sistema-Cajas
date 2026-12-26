namespace Domain.Entities;

// Cada fila es un login. Sirve para poder cerrar sesiones desde el servidor.
public class SesionUsuario
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    // Identificador único del token.
    public string Jti { get; set; } = string.Empty;

    public DateTime FechaInicio { get; set; } = DateTime.UtcNow;
    // Mismo vencimiento que el token.
    public DateTime FechaExpiracion { get; set; }

    public DateTime? FechaCierre { get; set; }
    // Por qué se cerró: logout, desactivado, cambio de rol, etc.
    public string? MotivoCierre { get; set; }

    public bool EstaActiva(DateTime ahora) =>
        FechaCierre is null && FechaExpiracion > ahora;

    public void Cerrar(DateTime ahora, string motivo)
    {
        if (FechaCierre is not null) return;
        // Si ya estaba cerrada, se conserva el primer motivo.
        FechaCierre = ahora;
        MotivoCierre = motivo;
    }
}