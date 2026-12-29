namespace Domain.Entities;

// Motivo del turno, por ejemplo pagar un servicio.
public class TipoAtencion
{
    public int Id { get; set; }

    // Las 2 letras del código del turno: AC, PS.
    public string Codigo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    public ICollection<Turno> Turnos { get; set; } = new List<Turno>();
}