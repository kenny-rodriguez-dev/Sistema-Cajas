using Application.Dtos;
using Application.Puertos.Entrada;
using Application.Puertos.Salida;
using Domain.Entities;
using Domain.Errores;

namespace Application.CasosDeUso;

// Cobrar mensualidades y ver los pagos de un cliente.
public class GestionPagos : IGestionPagos
{
    private readonly IRepositorioPagos _pagos;
    private readonly IRepositorioCajas _cajas;

    public GestionPagos(IRepositorioPagos pagos, IRepositorioCajas cajas)
    {
        _pagos = pagos;
        _cajas = cajas;
    }

    // Registra el pago de un mes.
    public async Task<PagoRegistradoDto> RegistrarAsync(RegistrarPagoDto dto, int cajeroId)
    {
        // Para cobrar hay que tener una caja abierta.
        if (await _cajas.ObtenerSesionAbiertaDeUsuarioAsync(cajeroId) is null)
            throw ReglaDeNegocioException.Conflicto("Debes abrir una sesión de caja para registrar pagos");

        // Solo se cobra un contrato activo.
        var contrato = await _pagos.ObtenerContratoConServicioAsync(dto.ContratoId)
            ?? throw ReglaDeNegocioException.NoEncontrado("El contrato no existe");

        if (!contrato.EstaActivo())
            throw ReglaDeNegocioException.Conflicto($"No se puede cobrar un contrato en estado {contrato.Estado}");

        // Reviso si ese mes ya está pagado.
        if (await _pagos.ExistePagoDelPeriodoAsync(contrato.ClienteId, dto.Periodo))
            throw ReglaDeNegocioException.Conflicto($"El periodo {dto.Periodo} ya está pagado");

        var pago = new Pago
        {
            ClienteId = contrato.ClienteId,
            ContratoId = contrato.Id,
            Periodo = dto.Periodo,

            // Precio del servicio en este momento. Si después sube, este pago no cambia.
            Monto = contrato.Servicio.Precio,

            // Forma de pago que tiene el contrato hoy.
            FormaPagoId = contrato.FormaPagoId,

            RegistradoPorUsuarioId = cajeroId
        };

        // El índice único evita el doble cobro si dos cajeros cobran a la vez.
        if (!await _pagos.RegistrarAsync(pago))
            throw ReglaDeNegocioException.Conflicto($"El periodo {dto.Periodo} acaba de ser pagado");

        return new PagoRegistradoDto(
            pago.Id, pago.Periodo, pago.Monto,
            $"Pago de {dto.Periodo} registrado: ${pago.Monto:F2}");
    }

    // Todos los pagos de un cliente.
    public async Task<List<PagoDto>> HistorialDeClienteAsync(int clienteId) =>
        (await _pagos.ListarDeClienteAsync(clienteId))
            .Select(p => new PagoDto
            {
                Id = p.Id,
                Periodo = p.Periodo,
                Monto = p.Monto,
                FormaPago = p.FormaPago.Descripcion,
                Servicio = p.Contrato.Servicio.Nombre,
                FechaPago = p.FechaPago,
                RegistradoPor = p.RegistradoPorUsuario.Username
            })
            .ToList();
}
