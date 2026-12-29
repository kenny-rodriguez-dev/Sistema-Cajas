using Application.CasosDeUso;
using Application.Dtos;
using Domain.Entities;
using Domain.Errores;

namespace Pruebas;

// Pruebas de los contratos y de los pagos.
public class ContratosYPagosPruebas
{
    private const int Cajero = 1;

    private readonly RelojDePrueba _reloj = new();
    private readonly ContratosEnMemoria _repositorio = new();
    private readonly CajasEnMemoria _cajas = new(new UsuariosEnMemoria());
    private readonly GestionContratos _contratos;
    private readonly GestionPagos _pagos;

    public ContratosYPagosPruebas()
    {
        _contratos = new GestionContratos(_repositorio, _reloj);
        _pagos = new GestionPagos(_repositorio, _cajas);
        _cajas.Sesiones.Add(new SesionCaja { CajaId = 1, UsuarioId = Cajero });
    }

    private Task<ContratoCreadoDto> Contratar() => _contratos.ContratarAsync(
        new CrearContratoDto { ClienteId = 1, ServicioId = 1, FormaPagoId = 1, MesesDuracion = 12 }, Cajero);

    private Task<PagoRegistradoDto> Pagar(int contratoId, string periodo) =>
        _pagos.RegistrarAsync(new RegistrarPagoDto { ContratoId = contratoId, Periodo = periodo }, Cajero);

    [Fact]
    public async Task Un_cliente_no_puede_tener_dos_contratos_activos()
    {
        await Contratar();

        await Assert.ThrowsAsync<ReglaDeNegocioException>(Contratar);
    }

    [Fact]
    public async Task Cambiar_de_servicio_crea_otro_contrato_y_conserva_la_fecha_fin()
    {
        var original = await Contratar();
        _reloj.Ahora = _reloj.Ahora.AddMonths(3);

        var cambio = await _contratos.CambiarServicioAsync(original.Id, 2, Cajero);

        var (anterior, nuevo) = (_repositorio.Datos[0], _repositorio.Datos[1]);
        Assert.Equal("SUS", anterior.Estado);
        Assert.Equal("REN", nuevo.Estado);
        Assert.Equal(anterior.Id, nuevo.ContratoAnteriorId);
        Assert.Equal(original.FechaFin, cambio.FechaFinConservada);
        Assert.Contains("mayor velocidad", cambio.Mensaje);
    }

    [Fact]
    public async Task Un_contrato_cancelado_ya_no_se_puede_modificar_ni_cobrar()
    {
        var contrato = await Contratar();

        Assert.Equal(_reloj.Ahora, await _contratos.CancelarAsync(contrato.Id));

        await Assert.ThrowsAsync<ReglaDeNegocioException>(() => _contratos.CancelarAsync(contrato.Id));
        await Assert.ThrowsAsync<ReglaDeNegocioException>(() => _contratos.CambiarServicioAsync(contrato.Id, 2, Cajero));
        await Assert.ThrowsAsync<ReglaDeNegocioException>(() => Pagar(contrato.Id, "2026-12"));
    }

    [Fact]
    public async Task El_monto_lo_pone_el_servicio_y_un_mes_no_se_paga_dos_veces()
    {
        var contrato = await Contratar();

        var pago = await Pagar(contrato.Id, "2026-12");
        Assert.Equal(20, pago.Monto);

        var error = await Assert.ThrowsAsync<ReglaDeNegocioException>(() => Pagar(contrato.Id, "2026-12"));
        Assert.Equal(TipoDeError.Conflicto, error.Tipo);

        // Un pago ya hecho no cambia aunque suba el precio.
        _repositorio.Servicios[0].Precio = 25;
        Assert.Equal(25, (await Pagar(contrato.Id, "2027-01")).Monto);
        Assert.Equal(20, _repositorio.Pagos[0].Monto);
    }

    [Fact]
    public async Task Sin_una_caja_abierta_no_se_puede_cobrar()
    {
        var contrato = await Contratar();
        _cajas.Sesiones.Clear();

        await Assert.ThrowsAsync<ReglaDeNegocioException>(() => Pagar(contrato.Id, "2026-12"));
    }
}
