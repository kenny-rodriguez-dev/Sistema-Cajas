namespace Domain.Entities;

public class Rol
{
    public int Id { get; set; }

    // Administrador, Gestor o Cajero.
    public string Nombre { get; set; } = string.Empty;

    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();

    public ICollection<OpcionMenuRol> OpcionesMenu { get; set; } = new List<OpcionMenuRol>();
}