namespace Domain.Entities;

// Persona que usa el sistema: administrador, gestor o cajero.
public class Usuario
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;

    public int RolId { get; set; }
    public Rol Rol { get; set; } = null!;

    public bool Activo { get; set; } = true;
    public bool Aprobado { get; set; } = false;

    public int? CreadoPorUsuarioId { get; set; }
    public int? AprobadoPorUsuarioId { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public ICollection<AsignacionCaja> Asignaciones { get; set; } = new List<AsignacionCaja>();
    public ICollection<SesionCaja> Sesiones { get; set; } = new List<SesionCaja>();

    public int IntentosFallidos { get; set; } = 0;

    // null si no está bloqueado. La fecha va en UTC.
    public DateTime? BloqueadoHasta { get; set; }

    // Bloqueo por intentos fallidos.
    public const int MaximoIntentos = 5;
    public static readonly TimeSpan DuracionBloqueo = TimeSpan.FromMinutes(15);

    // Recibe la hora como parámetro para poder probar el bloqueo sin esperar.
    public bool EstaBloqueado(DateTime ahora) =>
        BloqueadoHasta.HasValue && BloqueadoHasta.Value > ahora;

    // Suma un intento fallido y bloquea la cuenta si llega al límite.
    public void RegistrarIntentoFallido(DateTime ahora)
    {
        IntentosFallidos++;

        if (IntentosFallidos >= MaximoIntentos)
        {
            BloqueadoHasta = ahora.Add(DuracionBloqueo);
            // Cuando termina el bloqueo vuelve a tener 5 intentos.
            IntentosFallidos = 0;
        }
    }

    public void RegistrarIngresoExitoso()
    {
        // Una contraseña correcta reinicia el contador.
        IntentosFallidos = 0;
        BloqueadoHasta = null;
    }

    // Quita el bloqueo antes de tiempo.
    public void Desbloquear()
    {
        IntentosFallidos = 0;
        BloqueadoHasta = null;
    }

    public bool EsAdministrador() => RolId == Rol.Administrador;

    public void Aprobar(int administradorId)
    {
        Aprobado = true;
        AprobadoPorUsuarioId = administradorId;
    }
}
