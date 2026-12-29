using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

// El monto no se recibe. Lo pone el servidor con el precio del servicio.
public class RegistrarPagoDto
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Debes indicar el contrato")]
    public int ContratoId { get; set; }

    [Required(ErrorMessage = "El periodo es obligatorio")]
    [RegularExpression(@"^\d{4}-(0[1-9]|1[0-2])$",
        ErrorMessage = "El periodo debe tener el formato AAAA-MM")]
    // Formato AAAA-MM, con el mes entre 01 y 12.
    public string Periodo { get; set; } = string.Empty;
}

// Pago como lo ve la pantalla.
public class PagoDto
{
    public int Id { get; set; }
    public string Periodo { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string FormaPago { get; set; } = string.Empty;
    public string Servicio { get; set; } = string.Empty;
    public DateTime FechaPago { get; set; }
    public string RegistradoPor { get; set; } = string.Empty;
}