namespace Domain.Entities;

public class Contrato
{
    public int Id { get; set; }

    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public int ServicioId { get; set; }
    public Servicio Servicio { get; set; } = null!;

    public int FormaPagoId { get; set; }
    public FormaPago FormaPago { get; set; } = null!;

    public DateTime FechaInicio { get; set; }

    // Se conserva cuando cambia de servicio.
    public DateTime FechaFin { get; set; }

    // VIG = vigente, SUS = sustituido, REN = renovación, CAN = cancelado
    public string Estado { get; set; } = "VIG";

    // Solo tiene fecha si el cliente canceló.
    public DateTime? FechaCancelacion { get; set; }

    public int? ContratoAnteriorId { get; set; }
    // Contrato al que reemplaza este. Con esto se arma el historial del cliente.
    public Contrato? ContratoAnterior { get; set; }

    public int CreadoPorUsuarioId { get; set; }
    public Usuario CreadoPorUsuario { get; set; } = null!;

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
}