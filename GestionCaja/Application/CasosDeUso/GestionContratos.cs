using Application.Dtos;
using Application.Puertos.Entrada;
using Application.Puertos.Salida;
using Domain.Entities;
using Domain.Errores;

namespace Application.CasosDeUso;

// Procesos del cajero: contratar, cambio de servicio, cambio de forma de pago
// y cancelación de contrato.
public class GestionContratos : IGestionContratos
{
    private readonly IRepositorioContratos _contratos;
    private readonly TimeProvider _reloj;

    public GestionContratos(IRepositorioContratos contratos, TimeProvider reloj)
    {
        _contratos = contratos;
        _reloj = reloj;
    }

    public async Task<List<ServicioDto>> ListarServiciosAsync() =>
        (await _contratos.ListarServiciosAsync())
            .Select(s => new ServicioDto(
                s.Id, s.Nombre, s.Descripcion, s.VelocidadMbps, s.Precio,
                s.Equipos.Where(e => e.Activo).Select(e => e.Nombre).ToList()))
            .ToList();

    public async Task<List<FormaPagoDto>> ListarFormasPagoAsync() =>
        (await _contratos.ListarFormasPagoAsync())
            .Select(f => new FormaPagoDto(f.Id, f.Descripcion))
            .ToList();

    // Devuelve todos los contratos del cliente, no solo el actual.
    public async Task<List<ContratoDto>> HistorialDeClienteAsync(int clienteId) =>
        (await _contratos.ListarDeClienteAsync(clienteId)).Select(ADto).ToList();

    // Crea el contrato de un cliente.
    public async Task<ContratoCreadoDto> ContratarAsync(CrearContratoDto dto, int cajeroId)
    {
        if (!await _contratos.ExisteClienteActivoAsync(dto.ClienteId))
            throw ReglaDeNegocioException.NoEncontrado("El cliente no existe");

        await ObtenerServicioAsync(dto.ServicioId);
        await ExigirFormaPagoAsync(dto.FormaPagoId);

        var vigente = await _contratos.ObtenerVigenteDeClienteAsync(dto.ClienteId);
        if (vigente is not null)
            throw ReglaDeNegocioException.Conflicto(
                $"El cliente ya tiene el contrato {vigente.Id} activo. " +
                "Usa cambio de servicio o cancélalo primero.");

        var ahora = _reloj.Ahora();

        var contrato = new Contrato
        {
            ClienteId = dto.ClienteId,
            ServicioId = dto.ServicioId,
            FormaPagoId = dto.FormaPagoId,
            FechaInicio = ahora,
            FechaFin = ahora.AddMonths(dto.MesesDuracion),
            Estado = "VIG",
            CreadoPorUsuarioId = cajeroId
        };

        if (!await _contratos.CrearAsync(contrato))
            throw ReglaDeNegocioException.Conflicto("El cliente acaba de recibir otro contrato");

        return new ContratoCreadoDto(contrato.Id, "Contrato creado", contrato.FechaFin);
    }

    // Cambia el plan del cliente.
    public async Task<CambioServicioDto> CambiarServicioAsync(int contratoId, int nuevoServicioId, int cajeroId)
    {
        var actual = await ObtenerContratoAsync(contratoId);

        if (!actual.EstaActivo())
            throw ReglaDeNegocioException.Conflicto(
                $"El contrato está en estado {actual.Estado} y no se puede modificar");

        var nuevoServicio = await ObtenerServicioAsync(nuevoServicioId);

        if (nuevoServicio.Id == actual.ServicioId)
            throw ReglaDeNegocioException.DatoInvalido("El cliente ya tiene ese servicio");

        var contratoNuevo = actual.CrearRenovacion(nuevoServicio.Id, cajeroId, _reloj.Ahora());

        // El anterior queda como sustituido y se crea el nuevo, en una sola transacción.
        if (!await _contratos.SustituirAsync(actual, contratoNuevo))
            throw ReglaDeNegocioException.Conflicto("No se pudo completar el cambio de servicio");

        string direccion = nuevoServicio.VelocidadMbps > actual.Servicio.VelocidadMbps ? "mayor" : "menor";

        return new CambioServicioDto(
            actual.Id,
            contratoNuevo.Id,
            $"Cambio a servicio de {direccion} velocidad " +
            $"({actual.Servicio.VelocidadMbps} → {nuevoServicio.VelocidadMbps} Mbps)",
            contratoNuevo.FechaFin);
    }

    // Cambia la forma de pago del contrato.
    public async Task CambiarFormaPagoAsync(int contratoId, int nuevaFormaPagoId)
    {
        var contrato = await ObtenerContratoAsync(contratoId);

        if (!contrato.EstaActivo())
            throw ReglaDeNegocioException.Conflicto("El contrato no está activo");

        await ExigirFormaPagoAsync(nuevaFormaPagoId);

        // Aquí sí se edita el contrato, porque la forma de pago no cambia
        // el servicio ni el precio.
        contrato.FormaPagoId = nuevaFormaPagoId;
        await _contratos.GuardarAsync();
    }

    // Cancela el contrato y devuelve su fecha fin.
    public async Task<DateTime> CancelarAsync(int contratoId)
    {
        var contrato = await ObtenerContratoAsync(contratoId);
        contrato.Cancelar(_reloj.Ahora());
        await _contratos.GuardarAsync();
        return contrato.FechaFin;
    }

    // Estos tres buscan un dato y lanzan un error si no existe.
    private async Task<Contrato> ObtenerContratoAsync(int id) =>
        await _contratos.ObtenerConDetalleAsync(id)
            ?? throw ReglaDeNegocioException.NoEncontrado("El contrato no existe");

    private async Task<Servicio> ObtenerServicioAsync(int id) =>
        await _contratos.ObtenerServicioAsync(id)
            ?? throw ReglaDeNegocioException.NoEncontrado("El servicio no existe");

    private async Task ExigirFormaPagoAsync(int id)
    {
        if (!await _contratos.ExisteFormaPagoAsync(id))
            throw ReglaDeNegocioException.NoEncontrado("La forma de pago no existe");
    }

    // Datos del contrato que se envían a la pantalla.
    private static ContratoDto ADto(Contrato c) => new()
    {
        Id = c.Id,
        Cliente = $"{c.Cliente.Nombres} {c.Cliente.Apellidos}",
        Identificacion = c.Cliente.Identificacion,
        Servicio = c.Servicio.Nombre,
        VelocidadMbps = c.Servicio.VelocidadMbps,
        Precio = c.Servicio.Precio,
        FormaPago = c.FormaPago.Descripcion,
        Estado = c.Estado,
        FechaInicio = c.FechaInicio,
        FechaFin = c.FechaFin,
        ContratoAnteriorId = c.ContratoAnteriorId
    };
}
