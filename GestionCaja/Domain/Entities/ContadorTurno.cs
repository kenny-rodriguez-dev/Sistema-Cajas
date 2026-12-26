namespace Domain.Entities;

// Lleva el último número de turno de cada tipo. No uso un COUNT porque, si se
// borra un turno, el número se repetiría.
public class ContadorTurno
{
    public int TipoAtencionId { get; set; }
    public TipoAtencion TipoAtencion { get; set; } = null!;

    // La numeración empieza de nuevo cada día.
    public DateOnly Fecha { get; set; }

    public int UltimoNumero { get; set; }
}