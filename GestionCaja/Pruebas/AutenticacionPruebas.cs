using Application.CasosDeUso;
using Application.Dtos;
using Domain.Entities;
using Domain.Errores;

namespace Pruebas;

// Pruebas del inicio de sesión y de la recuperación de contraseña.
public class AutenticacionPruebas
{
    private readonly RelojDePrueba _reloj = new();
    private readonly UsuariosEnMemoria _usuarios = new();
    private readonly SesionesEnMemoria _sesiones = new();
    private readonly RecuperacionEnMemoria _recuperacion;
    private readonly Autenticacion _autenticacion;
    private readonly Usuario _cajero;

    public AutenticacionPruebas()
    {
        var claves = new ClavesEnMemoria();
        _recuperacion = new RecuperacionEnMemoria(_usuarios, _reloj);
        _autenticacion = new Autenticacion(
            _usuarios, _sesiones, _recuperacion, _recuperacion, new TokensEnMemoria(_reloj), claves, _recuperacion, _reloj);

        _cajero = new Usuario
        {
            Id = 1,
            Username = "cajero0001",
            Correo = "cajero@prueba.com",
            PasswordHash = claves.Proteger("Cajero1234"),
            RolId = 3,
            Rol = new Rol { Id = 3, Nombre = "Cajero" },
            Aprobado = true
        };
        _usuarios.Datos.Add(_cajero);
    }

    private Task<RespuestaLoginDto> Entrar(string clave) =>
        _autenticacion.IniciarSesionAsync(new LoginDto { Username = "cajero0001", Password = clave });

    [Fact]
    public async Task Con_la_clave_correcta_entra_y_queda_registrada_la_sesion()
    {
        var respuesta = await Entrar("Cajero1234");

        Assert.Equal("Cajero", respuesta.Rol);
        Assert.True(await _autenticacion.SesionActivaAsync(_sesiones.Datos.Single().Jti));
    }

    [Fact]
    public async Task Cinco_intentos_fallidos_bloquean_la_cuenta_quince_minutos()
    {
        for (var i = 0; i < Usuario.MaximoIntentos; i++)
        {
            var fallo = await Assert.ThrowsAsync<ReglaDeNegocioException>(() => Entrar("otra"));
            Assert.Equal(TipoDeError.NoAutorizado, fallo.Tipo);
        }

        // Bloqueada no entra ni con la clave correcta.
        var bloqueo = await Assert.ThrowsAsync<ReglaDeNegocioException>(() => Entrar("Cajero1234"));
        Assert.Equal(TipoDeError.Bloqueado, bloqueo.Tipo);

        _reloj.Ahora = _reloj.Ahora.AddMinutes(16);
        Assert.NotEmpty((await Entrar("Cajero1234")).Token);
    }

    [Fact]
    public async Task Un_usuario_sin_aprobar_no_puede_entrar()
    {
        _cajero.Aprobado = false;

        var error = await Assert.ThrowsAsync<ReglaDeNegocioException>(() => Entrar("Cajero1234"));

        Assert.Contains("pendiente de aprobación", error.Message);
        Assert.Empty(_sesiones.Datos);
    }

    [Fact]
    public async Task Al_restablecer_la_clave_se_cierran_las_sesiones_y_el_enlace_deja_de_servir()
    {
        await Entrar("Cajero1234");
        await _autenticacion.SolicitarRecuperacionAsync("cajero@prueba.com");
        var datos = new RestablecerPasswordDto { Token = _recuperacion.UltimoEnlace!, NuevaPassword = "Nueva1234" };

        await _autenticacion.RestablecerPasswordAsync(datos);

        Assert.False(await _autenticacion.SesionActivaAsync(_sesiones.Datos[0].Jti));
        Assert.NotEmpty((await Entrar("Nueva1234")).Token);
        await Assert.ThrowsAsync<ReglaDeNegocioException>(() => _autenticacion.RestablecerPasswordAsync(datos));
    }

    [Fact]
    public async Task El_enlace_de_recuperacion_vence_a_los_quince_minutos()
    {
        await _autenticacion.SolicitarRecuperacionAsync("cajero@prueba.com");
        _reloj.Ahora = _reloj.Ahora.AddMinutes(16);

        await Assert.ThrowsAsync<ReglaDeNegocioException>(() => _autenticacion.RestablecerPasswordAsync(
            new RestablecerPasswordDto { Token = _recuperacion.UltimoEnlace!, NuevaPassword = "Nueva1234" }));
    }

    [Fact]
    public async Task Un_correo_que_no_existe_no_da_error_ni_envia_nada()
    {
        await _autenticacion.SolicitarRecuperacionAsync("nadie@prueba.com");

        Assert.Null(_recuperacion.UltimoEnlace);
    }
}
