namespace Domain.Entities;

// Cada fila es una opción del menú lateral. Como está en la base, se puede
// cambiar sin volver a publicar el frontend.
public class OpcionMenu
{
    public int Id { get; set; }

    public string Etiqueta { get; set; } = string.Empty;

    public string Ruta { get; set; } = string.Empty;

    // Orden en que aparece en el menú.
    public int Orden { get; set; }

    public bool Activo { get; set; } = true;

    public ICollection<OpcionMenuRol> Roles { get; set; } = new List<OpcionMenuRol>();
}