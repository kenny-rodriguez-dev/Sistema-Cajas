namespace Domain.Entities;

// Qué cajeros pueden usar cada caja.
public class AsignacionCaja
{
    public int CajaId { get; set; }
    public Caja Caja { get; set; } = null!;

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;
}