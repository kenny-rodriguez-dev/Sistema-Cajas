namespace Domain.Entities;

// Turno de un cliente en una caja.
public class Turno
{
    public int Id { get; set; }

    // 2 letras y 4 números, por ejemplo AC0001.
    public string Codigo { get; set; } = string.Empty;

    public int TipoAtencionId { get; set; }
    public TipoAtencion TipoAtencion { get; set; } = null!;

    public int CajaId { get; set; }
    public Caja Caja { get; set; } = null!;

    public int? ClienteId { get; set; }
    // Queda en null hasta que el cajero atiende al cliente.
    public Cliente? Cliente { get; set; }

    public int? AtendidoPorUsuarioId { get; set; }
    public Usuario? AtendidoPorUsuario { get; set; }

    public int AsignadoPorUsuarioId { get; set; }
    // Gestor que asignó el turno.
    public Usuario AsignadoPorUsuario { get; set; } = null!;

    public DateOnly Fecha { get; set; }
    public DateTime FechaHoraEmision { get; set; } = DateTime.UtcNow;
    public DateTime? FechaHoraAtencion { get; set; }

    // PEN = pendiente, ATE = atendido, CAN = cancelado.
    // Son valores fijos, por eso uso un CHECK en la base y no otra tabla.
    public string Estado { get; set; } = "PEN";

    // Código del turno: 2 letras y 4 números.
    public static string CrearCodigo(string tipo, int numero) => $"{tipo}{numero:D4}";

    public void Atender(int cajeroId, DateTime ahora)
    {
        Estado = "ATE";
        AtendidoPorUsuarioId = cajeroId;
        FechaHoraAtencion = ahora;
    }

    // El número no se reutiliza: si se cancela el AC0005, sigue el AC0006.
    public void Cancelar() => Estado = "CAN";
}
