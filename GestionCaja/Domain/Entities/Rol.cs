namespace Domain.Entities;

// Rol del usuario. De esto depende lo que puede hacer.
public class Rol
{
    // Id del rol Administrador en la base.
    public const int Administrador = 1;

    public int Id { get; set; }

    // Administrador, Gestor o Cajero.
    public string Nombre { get; set; } = string.Empty;

    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();

    public ICollection<OpcionMenuRol> OpcionesMenu { get; set; } = new List<OpcionMenuRol>();
}