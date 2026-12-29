using Application.Dtos;
using Application.Puertos.Entrada;
using Application.Puertos.Salida;
using Domain.Entities;
using Domain.Errores;

namespace Application.CasosDeUso;

// Inicio de sesión, cierre de sesión y recuperación de contraseña.
public class Autenticacion : IAutenticacion
{
    private static readonly TimeSpan VidaDelEnlace = TimeSpan.FromMinutes(15);

    private readonly IRepositorioUsuarios _usuarios;
    private readonly IRepositorioSesiones _sesiones;
    private readonly IRepositorioRecuperacion _recuperacion;
    private readonly IServicioRecuperacion _servicioRecuperacion;
    private readonly IGeneradorDeTokens _tokens;
    private readonly IProtectorDeClaves _claves;
    private readonly INotificadorRecuperacion _notificador;
    private readonly TimeProvider _reloj;

    public Autenticacion(
        IRepositorioUsuarios usuarios,
        IRepositorioSesiones sesiones,
        IRepositorioRecuperacion recuperacion,
        IServicioRecuperacion servicioRecuperacion,
        IGeneradorDeTokens tokens,
        IProtectorDeClaves claves,
        INotificadorRecuperacion notificador,
        TimeProvider reloj)
    {
        _usuarios = usuarios;
        _sesiones = sesiones;
        _recuperacion = recuperacion;
        _servicioRecuperacion = servicioRecuperacion;
        _tokens = tokens;
        _claves = claves;
        _notificador = notificador;
        _reloj = reloj;
    }

    // Revisa el usuario y la contraseña, y entrega el token.
    public async Task<RespuestaLoginDto> IniciarSesionAsync(LoginDto dto)
    {
        var ahora = _reloj.Ahora();
        var usuario = await _usuarios.ObtenerPorUsernameAsync(dto.Username);

        if (usuario is null)
            throw ReglaDeNegocioException.NoAutorizado("Usuario o contraseña incorrectos");

        // El bloqueo se revisa antes que la contraseña.
        if (usuario.EstaBloqueado(ahora))
        {
            int minutos = (int)Math.Ceiling((usuario.BloqueadoHasta!.Value - ahora).TotalMinutes);
            throw ReglaDeNegocioException.Bloqueado(
                $"Cuenta bloqueada por demasiados intentos fallidos. Intenta en {minutos} minuto(s).");
        }

        if (!_claves.Coincide(dto.Password, usuario.PasswordHash))
        {
            usuario.RegistrarIntentoFallido(ahora);
            await _usuarios.GuardarAsync();
            throw ReglaDeNegocioException.NoAutorizado("Usuario o contraseña incorrectos");
        }

        usuario.RegistrarIngresoExitoso();
        await _usuarios.GuardarAsync();

        if (!usuario.Activo)
            throw ReglaDeNegocioException.NoAutorizado("El usuario está inactivo");

        if (!usuario.Aprobado)
            throw ReglaDeNegocioException.NoAutorizado(
                "El usuario está pendiente de aprobación por un administrador");

        var (token, expira, jti) = _tokens.GenerarToken(usuario);

        // Guardo la sesión. Si no queda registrada, el token se rechaza.
        await _sesiones.CrearAsync(new SesionUsuario
        {
            UsuarioId = usuario.Id,
            Jti = jti,
            FechaExpiracion = expira
        });

        return new RespuestaLoginDto
        {
            Token = token,
            Username = usuario.Username,
            Rol = usuario.Rol.Nombre,
            Expira = expira
        };
    }

    // La sesión se cierra en el servidor. Así el token deja de servir aunque
    // alguien lo haya copiado.
    public async Task CerrarSesionAsync(string jti)
    {
        var sesion = await _sesiones.ObtenerPorJtiAsync(jti);
        sesion?.Cerrar(_reloj.Ahora(), "logout");
        await _sesiones.GuardarAsync();
    }

    public Task<bool> SesionActivaAsync(string jti) => _sesiones.EstaActivaAsync(jti, _reloj.Ahora());

    // Envía el enlace para cambiar la contraseña.
    public async Task SolicitarRecuperacionAsync(string correo)
    {
        var usuario = await _recuperacion.BuscarPorCorreoAsync(correo);

        // Si el correo no existe no aviso, para no revelar quién tiene cuenta.
        if (usuario is null) return;

        await _recuperacion.InvalidarTokensDeUsuarioAsync(usuario.Id);

        var (tokenPlano, tokenHash) = _servicioRecuperacion.GenerarToken();
        var expira = _reloj.Ahora().Add(VidaDelEnlace);

        await _recuperacion.CrearTokenAsync(new TokenRecuperacion
        {
            UsuarioId = usuario.Id,
            TokenHash = tokenHash,
            FechaExpiracion = expira
        });

        await _notificador.EnviarEnlaceAsync(usuario, tokenPlano, expira);
    }

    // Cambia la contraseña con el enlace que recibió el usuario.
    public async Task RestablecerPasswordAsync(RestablecerPasswordDto dto)
    {
        var ahora = _reloj.Ahora();
        var vigentes = await _recuperacion.ObtenerTokensVigentesAsync();

        var token = vigentes.FirstOrDefault(t => _servicioRecuperacion.VerificarToken(dto.Token, t.TokenHash))
            ?? throw ReglaDeNegocioException.DatoInvalido(
                "El enlace no es válido o ya expiró. Solicita uno nuevo.");

        var usuario = token.Usuario;
        usuario.PasswordHash = _claves.Proteger(dto.NuevaPassword);
        usuario.Desbloquear();

        // Al cambiar la contraseña se cierran todas las sesiones abiertas.
        await _sesiones.CerrarTodasDeUsuarioAsync(usuario.Id, ahora, "cambio de contraseña");

        token.FechaUso = ahora;

        // Un solo guardado para la contraseña, el desbloqueo, las sesiones y el token.
        // Si algo falla, no se guarda nada.
        await _recuperacion.GuardarAsync();
    }
}
