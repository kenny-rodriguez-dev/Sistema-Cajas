namespace Domain.Entities;

// Pago de un mes de servicio.
public class Pago
{
    public int Id { get; set; }

    public int ClienteId { get; set; }
    // Se guarda el cliente para poder validar un solo pago por mes.
    public Cliente Cliente { get; set; } = null!;

    public int ContratoId { get; set; }
    public Contrato Contrato { get; set; } = null!;

    // Mes que se paga, con formato AAAA-MM.
    public string Periodo { get; set; } = string.Empty;

    // Precio al momento de cobrar.
    public decimal Monto { get; set; }

    public int FormaPagoId { get; set; }
    // Forma de pago que tenía el contrato ese día.
    public FormaPago FormaPago { get; set; } = null!;

    public DateTime FechaPago { get; set; } = DateTime.UtcNow;

    public int RegistradoPorUsuarioId { get; set; }
    public Usuario RegistradoPorUsuario { get; set; } = null!;
}