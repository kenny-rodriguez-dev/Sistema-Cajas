namespace Domain.Entities;

// Registra qué cajero usó cada caja y a qué hora.
public class SesionCaja
{
    public int Id { get; set; }

    public int CajaId { get; set; }
    public Caja Caja { get; set; } = null!;

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public DateTime FechaApertura { get; set; } = DateTime.UtcNow;

    // null significa que la caja sigue abierta.
    public DateTime? FechaCierre { get; set; }
}