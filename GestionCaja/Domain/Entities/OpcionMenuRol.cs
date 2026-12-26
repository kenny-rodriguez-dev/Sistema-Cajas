namespace Domain.Entities;

// Tabla intermedia: qué roles ven cada opción del menú.
// La llave es la combinación de las dos columnas.
public class OpcionMenuRol
{
    public int OpcionMenuId { get; set; }
    public OpcionMenu OpcionMenu { get; set; } = null!;

    public int RolId { get; set; }
    public Rol Rol { get; set; } = null!;
}