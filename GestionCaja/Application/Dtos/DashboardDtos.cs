namespace Application.Dtos;

// Datos de la pantalla de bienvenida.
public class BienvenidaDto
{
    public string Username { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public DateTime MiembroDesde { get; set; }

    // Cambia según el rol: el cajero ve los que atendió, el gestor los que asignó
    // y el administrador todos.
    public int TurnosAtendidosHoy { get; set; }

    // Texto que explica qué significa ese número para el usuario.
    public string DescripcionTurnos { get; set; } = string.Empty;

    // Solo para gestor y administrador. Si es null, no se muestra la tarjeta.
    public int? UsuariosPendientesAprobacion { get; set; }
}

// Datos del dashboard del administrador.
public class DashboardDto
{
    public IndicadoresUsuariosDto Usuarios { get; set; } = new();
    public List<IndicadorCajaDto> Cajas { get; set; } = new();
    public int TurnosEmitidos { get; set; }
    public int TurnosAtendidos { get; set; }
    public int TurnosPendientes { get; set; }
    public int ContratosActivos { get; set; }
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
}

// Cantidad de usuarios en cada estado.
public class IndicadoresUsuariosDto
{
    public int Total { get; set; }
    public int Activos { get; set; }
    public int Inactivos { get; set; }
    public int PendientesAprobacion { get; set; }
    public int Bloqueados { get; set; }
    public int Gestores { get; set; }
    public int Cajeros { get; set; }

    // Usuarios con al menos una sesión iniciada.
    public int ConSesionActiva { get; set; }

    // Se calcula, no se guarda.
    public int SinSesionActiva => Total - ConSesionActiva;

    // Usuarios con una caja abierta.
    public int OperandoCaja { get; set; }
}

// Datos de cada caja.
public class IndicadorCajaDto
{
    public string Caja { get; set; } = string.Empty;
    public int CajerosAsignados { get; set; }
    public int TurnosAtendidos { get; set; }
    public string? OcupadaPor { get; set; }
}