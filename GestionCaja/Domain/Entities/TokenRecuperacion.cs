namespace Domain.Entities;

// Token para cambiar la contraseña.
public class TokenRecuperacion
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    // Se guarda el hash y no el token, para que no sirva si alguien lee la base.
    public string TokenHash { get; set; } = string.Empty;

    // Vence en 15 minutos.
    public DateTime FechaExpiracion { get; set; }

    // null si todavía no se usa. Solo sirve una vez.
    public DateTime? FechaUso { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}