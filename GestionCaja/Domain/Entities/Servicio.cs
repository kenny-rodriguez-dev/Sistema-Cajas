namespace Domain.Entities;

// Plan de internet, con su velocidad y su precio.
public class Servicio
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;

    // Se usa para saber si el cambio es a mayor o menor velocidad.
    public int VelocidadMbps { get; set; }

    // decimal y no double, para no tener errores de redondeo con el dinero.
    public decimal Precio { get; set; }

    public bool Activo { get; set; } = true;

    public ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
}