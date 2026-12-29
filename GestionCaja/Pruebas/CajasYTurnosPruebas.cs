using Application.CasosDeUso;
using Application.Dtos;
using Domain.Entities;
using Domain.Errores;

namespace Pruebas;

// Pruebas de las cajas y de los turnos.
public class CajasYTurnosPruebas
{
    private const int Gestor = 9;

    private readonly RelojDePrueba _reloj = new();
    private readonly TurnosEnMemoria _repositorioTurnos = new();
    private readonly GestionCajas _cajas;
    private readonly GestionTurnos _turnos;

    public CajasYTurnosPruebas()
    {
        var usuarios = new UsuariosEnMemoria();
        for (var id = 1; id <= 3; id++)
            usuarios.Datos.Add(new Usuario { Id = id, Username = $"cajero{id}", RolId = 3, Rol = new Rol { Nombre = "Cajero" } });
        usuarios.Datos.Add(new Usuario { Id = Gestor, Username = "gestor", RolId = 2, Rol = new Rol { Nombre = "Gestor" } });

        var repositorioCajas = new CajasEnMemoria(usuarios);
        _cajas = new GestionCajas(repositorioCajas);
        _turnos = new GestionTurnos(_repositorioTurnos, repositorioCajas, _reloj);
    }

    private Task<TurnoCreadoDto> CrearTurno(int caja, int tipo = 1) =>
        _turnos.CrearAsync(new CrearTurnoDto { CajaId = caja, TipoAtencionId = tipo }, Gestor);

    [Fact]
    public async Task Una_caja_acepta_maximo_dos_cajeros()
    {
        await _cajas.AsignarCajeroAsync(1, 1);
        await _cajas.AsignarCajeroAsync(1, 2);

        var error = await Assert.ThrowsAsync<ReglaDeNegocioException>(() => _cajas.AsignarCajeroAsync(1, 3));

        Assert.Equal(TipoDeError.Conflicto, error.Tipo);
    }

    [Fact]
    public async Task Solo_se_asignan_usuarios_con_rol_cajero()
    {
        var error = await Assert.ThrowsAsync<ReglaDeNegocioException>(() => _cajas.AsignarCajeroAsync(1, Gestor));

        Assert.Equal(TipoDeError.DatoInvalido, error.Tipo);
    }

    [Fact]
    public async Task Dos_cajeros_no_pueden_abrir_la_misma_caja()
    {
        await _cajas.AsignarCajeroAsync(1, 1);
        await _cajas.AsignarCajeroAsync(1, 2);
        await _cajas.AbrirAsync(1, 1);

        await Assert.ThrowsAsync<ReglaDeNegocioException>(() => _cajas.AbrirAsync(1, 2));

        // Cuando el primero cierra, el segundo ya puede abrirla.
        await _cajas.CerrarAsync(1);
        await _cajas.AbrirAsync(1, 2);
    }

    [Fact]
    public async Task No_se_quita_a_un_cajero_que_tiene_la_caja_abierta()
    {
        await _cajas.AsignarCajeroAsync(1, 1);
        await _cajas.AbrirAsync(1, 1);

        await Assert.ThrowsAsync<ReglaDeNegocioException>(() => _cajas.QuitarCajeroAsync(1, 1));
    }

    [Fact]
    public async Task El_codigo_lleva_el_tipo_y_un_numero_que_empieza_de_nuevo_cada_dia()
    {
        Assert.Equal("AC0001", (await CrearTurno(1)).Codigo);
        Assert.Equal("AC0002", (await CrearTurno(1)).Codigo);
        Assert.Equal("PS0001", (await CrearTurno(1, tipo: 2)).Codigo);

        _reloj.Ahora = _reloj.Ahora.AddDays(1);
        Assert.Equal("AC0001", (await CrearTurno(1)).Codigo);
    }

    [Fact]
    public async Task Un_turno_cancelado_no_libera_su_numero()
    {
        var primero = await CrearTurno(1);
        await _turnos.CancelarAsync(primero.Id);

        Assert.Equal("AC0002", (await CrearTurno(1)).Codigo);
    }

    [Fact]
    public async Task El_cajero_solo_atiende_turnos_de_su_caja_abierta()
    {
        var propio = await CrearTurno(1);
        var ajeno = await CrearTurno(2);
        await _cajas.AsignarCajeroAsync(1, 1);

        var sinCaja = await Assert.ThrowsAsync<ReglaDeNegocioException>(() => _turnos.AtenderAsync(propio.Id, 1));
        Assert.Equal(TipoDeError.Conflicto, sinCaja.Tipo);

        await _cajas.AbrirAsync(1, 1);
        var otraCaja = await Assert.ThrowsAsync<ReglaDeNegocioException>(() => _turnos.AtenderAsync(ajeno.Id, 1));
        Assert.Equal(TipoDeError.NoPermitido, otraCaja.Tipo);

        await _turnos.AtenderAsync(propio.Id, 1);
        Assert.Equal("ATE", _repositorioTurnos.Datos.Single(t => t.Id == propio.Id).Estado);
    }
}
