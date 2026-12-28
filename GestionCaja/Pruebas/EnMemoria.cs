using Application.Puertos.Salida;
using Domain.Entities;

namespace Pruebas;

// Adaptadores de mentira: guardan los datos en listas y no en SQL Server.
// Se pueden usar porque los casos de uso solo conocen las interfaces.

public class RelojDePrueba : TimeProvider
{
    public DateTime Ahora { get; set; } = new(2026, 12, 28, 15, 0, 0, DateTimeKind.Utc);
    public override DateTimeOffset GetUtcNow() => new(Ahora);
}

public class ClavesEnMemoria : IProtectorDeClaves
{
    public string Proteger(string clave) => $"hash:{clave}";
    public bool Coincide(string clave, string hash) => hash == Proteger(clave);
}

public class TokensEnMemoria : IGeneradorDeTokens
{
    private readonly RelojDePrueba _reloj;
    public TokensEnMemoria(RelojDePrueba reloj) => _reloj = reloj;

    public (string token, DateTime expira, string jti) GenerarToken(Usuario usuario)
    {
        var jti = Guid.NewGuid().ToString();
        return ($"token-{jti}", _reloj.Ahora.AddHours(1), jti);
    }
}

public class UsuariosEnMemoria : IRepositorioUsuarios
{
    public List<Usuario> Datos { get; } = new();

    public Task<Usuario?> ObtenerConRolAsync(int id) => Task.FromResult(Datos.FirstOrDefault(u => u.Id == id));
    public Task<Usuario?> ObtenerPorUsernameAsync(string username) =>
        Task.FromResult(Datos.FirstOrDefault(u => u.Username == username));
    public Task<List<Usuario>> ListarAsync() => Task.FromResult(Datos.ToList());
    public Task<bool> ExisteUsernameAsync(string username) => Task.FromResult(Datos.Any(u => u.Username == username));
    public Task<bool> ExisteRolAsync(int rolId) => Task.FromResult(rolId is >= 1 and <= 3);
    public Task GuardarAsync() => Task.CompletedTask;
    public Task<int> ContarAdministradoresActivosAsync() =>
        Task.FromResult(Datos.Count(u => u.EsAdministrador() && u.Activo));

    public Task CrearAsync(Usuario usuario)
    {
        usuario.Id = Datos.Count + 1;
        Datos.Add(usuario);
        return Task.CompletedTask;
    }
}

public class SesionesEnMemoria : IRepositorioSesiones
{
    public List<SesionUsuario> Datos { get; } = new();

    public Task<bool> EstaActivaAsync(string jti, DateTime ahora) =>
        Task.FromResult(Datos.Any(s => s.Jti == jti && s.EstaActiva(ahora)));
    public Task<SesionUsuario?> ObtenerPorJtiAsync(string jti) =>
        Task.FromResult(Datos.FirstOrDefault(s => s.Jti == jti));
    public Task GuardarAsync() => Task.CompletedTask;

    public Task CrearAsync(SesionUsuario sesion)
    {
        Datos.Add(sesion);
        return Task.CompletedTask;
    }

    public Task<int> CerrarTodasDeUsuarioAsync(int usuarioId, DateTime ahora, string motivo)
    {
        var activas = Datos.Where(s => s.UsuarioId == usuarioId && s.EstaActiva(ahora)).ToList();
        activas.ForEach(s => s.Cerrar(ahora, motivo));
        return Task.FromResult(activas.Count);
    }

    public Task<Dictionary<int, int>> ContarActivasPorUsuarioAsync(DateTime ahora) =>
        Task.FromResult(Datos.Where(s => s.EstaActiva(ahora)).GroupBy(s => s.UsuarioId).ToDictionary(g => g.Key, g => g.Count()));
}

// Sirve de repositorio de tokens y también guarda el último enlace "enviado".
public class RecuperacionEnMemoria : IRepositorioRecuperacion, IServicioRecuperacion, INotificadorRecuperacion
{
    private readonly UsuariosEnMemoria _usuarios;
    private readonly RelojDePrueba _reloj;

    public RecuperacionEnMemoria(UsuariosEnMemoria usuarios, RelojDePrueba reloj)
    {
        _usuarios = usuarios;
        _reloj = reloj;
    }

    public List<TokenRecuperacion> Datos { get; } = new();
    public string? UltimoEnlace { get; private set; }

    public Task<Usuario?> BuscarPorCorreoAsync(string correo) =>
        Task.FromResult(_usuarios.Datos.FirstOrDefault(u => u.Correo == correo && u.Activo && u.Aprobado));

    public Task InvalidarTokensDeUsuarioAsync(int usuarioId)
    {
        foreach (var t in Datos.Where(t => t.UsuarioId == usuarioId && t.FechaUso is null)) t.FechaUso = _reloj.Ahora;
        return Task.CompletedTask;
    }

    public Task CrearTokenAsync(TokenRecuperacion token)
    {
        token.Usuario = _usuarios.Datos.First(u => u.Id == token.UsuarioId);
        Datos.Add(token);
        return Task.CompletedTask;
    }

    public Task<List<TokenRecuperacion>> ObtenerTokensVigentesAsync() =>
        Task.FromResult(Datos.Where(t => t.FechaUso is null && t.FechaExpiracion > _reloj.Ahora).ToList());

    public Task GuardarAsync() => Task.CompletedTask;

    public (string tokenPlano, string tokenHash) GenerarToken()
    {
        var token = Guid.NewGuid().ToString("N");
        return (token, $"hash:{token}");
    }

    public bool VerificarToken(string tokenPlano, string tokenHash) => tokenHash == $"hash:{tokenPlano}";

    public Task EnviarEnlaceAsync(Usuario usuario, string token, DateTime expira)
    {
        UltimoEnlace = token;
        return Task.CompletedTask;
    }
}

public class CajasEnMemoria : IRepositorioCajas
{
    private readonly UsuariosEnMemoria _usuarios;
    public CajasEnMemoria(UsuariosEnMemoria usuarios) => _usuarios = usuarios;

    public List<Caja> Datos { get; } = new() { new() { Id = 1, Nombre = "Caja 1" }, new() { Id = 2, Nombre = "Caja 2" } };
    public List<AsignacionCaja> Asignaciones { get; } = new();
    public List<SesionCaja> Sesiones { get; } = new();

    public Task<List<Caja>> ListarConDetalleAsync() => Task.FromResult(Datos.ToList());
    public Task<List<Caja>> ListarDeCajeroAsync(int usuarioId) =>
        Task.FromResult(Datos.Where(c => Asignaciones.Any(a => a.CajaId == c.Id && a.UsuarioId == usuarioId)).ToList());
    public Task<Caja?> ObtenerAsync(int cajaId) => Task.FromResult(Datos.FirstOrDefault(c => c.Id == cajaId));
    public Task<Usuario?> ObtenerUsuarioAsync(int usuarioId) => _usuarios.ObtenerConRolAsync(usuarioId);
    public Task<int> ContarAsignadosAsync(int cajaId) => Task.FromResult(Asignaciones.Count(a => a.CajaId == cajaId));
    public Task<bool> EstaAsignadoAsync(int cajaId, int usuarioId) =>
        Task.FromResult(Asignaciones.Any(a => a.CajaId == cajaId && a.UsuarioId == usuarioId));
    public Task<SesionCaja?> ObtenerSesionAbiertaDeUsuarioAsync(int usuarioId) =>
        Task.FromResult(Sesiones.FirstOrDefault(s => s.UsuarioId == usuarioId && s.FechaCierre is null));
    public Task<bool> HaySesionAbiertaEnCajaAsync(int cajaId) =>
        Task.FromResult(Sesiones.Any(s => s.CajaId == cajaId && s.FechaCierre is null));

    public Task AsignarAsync(AsignacionCaja asignacion)
    {
        Asignaciones.Add(asignacion);
        return Task.CompletedTask;
    }

    public Task<bool> AbrirSesionAsync(SesionCaja sesion)
    {
        Sesiones.Add(sesion);
        return Task.FromResult(true);
    }

    public Task CerrarSesionAsync(SesionCaja sesion)
    {
        sesion.FechaCierre = DateTime.UtcNow;
        return Task.CompletedTask;
    }

    public Task QuitarAsignacionAsync(int cajaId, int usuarioId)
    {
        Asignaciones.RemoveAll(a => a.CajaId == cajaId && a.UsuarioId == usuarioId);
        return Task.CompletedTask;
    }
}

public class TurnosEnMemoria : IRepositorioTurnos
{
    private readonly Dictionary<(int, DateOnly), int> _contadores = new();

    public List<TipoAtencion> Tipos { get; } = new()
    {
        new() { Id = 1, Codigo = "AC", Descripcion = "Atención al cliente" },
        new() { Id = 2, Codigo = "PS", Descripcion = "Pago de servicio" }
    };
    public List<Turno> Datos { get; } = new();

    public Task<int> SiguienteNumeroAsync(int tipoAtencionId, DateOnly fecha)
    {
        var numero = _contadores.GetValueOrDefault((tipoAtencionId, fecha)) + 1;
        _contadores[(tipoAtencionId, fecha)] = numero;
        return Task.FromResult(numero);
    }

    public Task<TipoAtencion?> ObtenerTipoAsync(int id) => Task.FromResult(Tipos.FirstOrDefault(t => t.Id == id));
    public Task<List<TipoAtencion>> ListarTiposAsync() => Task.FromResult(Tipos.ToList());
    public Task<List<Turno>> ListarDelDiaAsync(DateOnly fecha, int? cajaId) =>
        Task.FromResult(Datos.Where(t => t.Fecha == fecha && (cajaId is null || t.CajaId == cajaId)).ToList());
    public Task<Turno?> ObtenerPendienteAsync(int turnoId) =>
        Task.FromResult(Datos.FirstOrDefault(t => t.Id == turnoId && t.Estado == "PEN"));
    public Task GuardarAsync() => Task.CompletedTask;
    public Task<int> ContarAtendidosDelDiaAsync(DateOnly fecha, int? usuarioId) =>
        Task.FromResult(Datos.Count(t => t.Fecha == fecha && t.Estado == "ATE"));

    public Task CrearAsync(Turno turno)
    {
        turno.Id = Datos.Count + 1;
        Datos.Add(turno);
        return Task.CompletedTask;
    }
}

public class ContratosEnMemoria : IRepositorioContratos, IRepositorioPagos
{
    public List<Servicio> Servicios { get; } = new()
    {
        new() { Id = 1, Nombre = "Básico", VelocidadMbps = 100, Precio = 20 },
        new() { Id = 2, Nombre = "Rápido", VelocidadMbps = 300, Precio = 30 }
    };
    public List<Contrato> Datos { get; } = new();
    public List<Pago> Pagos { get; } = new();

    public Task<Contrato?> ObtenerVigenteDeClienteAsync(int clienteId) =>
        Task.FromResult(Datos.FirstOrDefault(c => c.ClienteId == clienteId && c.EstaActivo()));
    public Task<Contrato?> ObtenerConDetalleAsync(int id) => Task.FromResult(Datos.FirstOrDefault(c => c.Id == id));
    public Task<Contrato?> ObtenerContratoConServicioAsync(int id) => ObtenerConDetalleAsync(id);
    Task<List<Contrato>> IRepositorioContratos.ListarDeClienteAsync(int clienteId) =>
        Task.FromResult(Datos.Where(c => c.ClienteId == clienteId).ToList());
    public Task<Servicio?> ObtenerServicioAsync(int id) => Task.FromResult(Servicios.FirstOrDefault(s => s.Id == id));
    public Task<bool> ExisteFormaPagoAsync(int id) => Task.FromResult(id is >= 1 and <= 3);
    public Task<bool> ExisteClienteActivoAsync(int id) => Task.FromResult(id == 1);
    public Task<List<Servicio>> ListarServiciosAsync() => Task.FromResult(Servicios.ToList());
    public Task<List<FormaPago>> ListarFormasPagoAsync() => Task.FromResult(new List<FormaPago>());
    public Task GuardarAsync() => Task.CompletedTask;

    public Task<bool> CrearAsync(Contrato contrato)
    {
        contrato.Id = Datos.Count + 1;
        contrato.Servicio = Servicios.First(s => s.Id == contrato.ServicioId);
        Datos.Add(contrato);
        return Task.FromResult(true);
    }

    public Task<bool> SustituirAsync(Contrato anterior, Contrato nuevo)
    {
        anterior.Sustituir();
        return CrearAsync(nuevo);
    }

    public Task<bool> ExistePagoDelPeriodoAsync(int clienteId, string periodo) =>
        Task.FromResult(Pagos.Any(p => p.ClienteId == clienteId && p.Periodo == periodo));

    public Task<bool> RegistrarAsync(Pago pago)
    {
        Pagos.Add(pago);
        return Task.FromResult(true);
    }

    Task<List<Pago>> IRepositorioPagos.ListarDeClienteAsync(int clienteId) =>
        Task.FromResult(Pagos.Where(p => p.ClienteId == clienteId).ToList());
}
