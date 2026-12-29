using Domain.Errores;

namespace Domain.Entities;

// Contrato de un cliente, con su plan y su forma de pago.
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

    // Un contrato renovado (REN) también está activo.
    public bool EstaActivo() => Estado is "VIG" or "REN";

    public void Sustituir() => Estado = "SUS";

    // El contrato no se edita al cambiar de plan: se crea otro que apunta a este.
    public Contrato CrearRenovacion(int servicioId, int usuarioId, DateTime ahora) => new()
    {
        ClienteId = ClienteId,
        ServicioId = servicioId,
        FormaPagoId = FormaPagoId,
        FechaInicio = ahora,

        // La fecha fin se copia del contrato anterior, porque el plazo no cambia.
        FechaFin = FechaFin,

        Estado = "REN",
        ContratoAnteriorId = Id,
        CreadoPorUsuarioId = usuarioId
    };

    public void Cancelar(DateTime ahora)
    {
        if (Estado == "CAN")
            throw ReglaDeNegocioException.Conflicto("El contrato ya está cancelado");

        if (Estado == "SUS")
            throw ReglaDeNegocioException.Conflicto("Ese contrato fue sustituido; cancela el vigente");

        Estado = "CAN";
        FechaCancelacion = ahora;
        // Al cancelar, la fecha fin pasa a ser la de hoy.
        FechaFin = ahora;
    }
}
