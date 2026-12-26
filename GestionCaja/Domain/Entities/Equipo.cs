namespace Domain.Entities;

// Equipos que vienen con el servicio, como el router.
public class Equipo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public int ServicioId { get; set; }
    public Servicio Servicio { get; set; } = null!;

    public bool Activo { get; set; } = true;
}