using Application.Dtos;
using Application.Puertos.Entrada;
using Application.Puertos.Salida;
using Domain.Entities;
using Domain.Errores;

namespace Application.CasosDeUso;

// Crear, aprobar, editar, desactivar e importar usuarios.
public class GestionUsuarios : IGestionUsuarios
{
    private readonly IRepositorioUsuarios _usuarios;
    private readonly IRepositorioSesiones _sesiones;
    private readonly IProtectorDeClaves _claves;
    private readonly ILectorUsuariosArchivo _lector;
    private readonly TimeProvider _reloj;

    public GestionUsuarios(
        IRepositorioUsuarios usuarios,
        IRepositorioSesiones sesiones,
        IProtectorDeClaves claves,
        ILectorUsuariosArchivo lector,
        TimeProvider reloj)
    {
        _usuarios = usuarios;
        _sesiones = sesiones;
        _claves = claves;
        _lector = lector;
        _reloj = reloj;
    }

    // Todos los usuarios, con las sesiones que tienen abiertas.
    public async Task<List<UsuarioListaDto>> ListarAsync()
    {
        var ahora = _reloj.Ahora();
        var usuarios = await _usuarios.ListarAsync();
        var nombres = usuarios.ToDictionary(u => u.Id, u => u.Username);
        // Dos consultas para toda la lista, no una por usuario.
        var sesionesPorUsuario = await _sesiones.ContarActivasPorUsuarioAsync(ahora);

        return usuarios.Select(u => new UsuarioListaDto
        {
            Id = u.Id,
            Username = u.Username,
            Correo = u.Correo,
            Rol = u.Rol.Nombre,
            RolId = u.RolId,
            Activo = u.Activo,
            Aprobado = u.Aprobado,
            FechaCreacion = u.FechaCreacion,
            CreadoPor = u.CreadoPorUsuarioId is int autor ? nombres.GetValueOrDefault(autor) : null,
            BloqueadoHasta = u.EstaBloqueado(ahora) ? u.BloqueadoHasta : null,
            // Si no tiene sesiones, devuelve 0.
            SesionesActivas = sesionesPorUsuario.GetValueOrDefault(u.Id)
        }).ToList();
    }

    // Crea un gestor o un cajero.
    public async Task<UsuarioCreadoDto> CrearAsync(CrearUsuarioDto dto, int autorId, bool autorEsAdministrador)
    {
        if (await _usuarios.ExisteUsernameAsync(dto.Username))
            throw ReglaDeNegocioException.Conflicto($"El usuario '{dto.Username}' ya existe");

        await ExigirRolAsync(dto.RolId);

        // Los que crea un gestor quedan pendientes de aprobación.
        var usuario = Nuevo(dto, autorId);
        if (autorEsAdministrador) usuario.Aprobar(autorId);

        await _usuarios.CrearAsync(usuario);

        return new UsuarioCreadoDto(usuario.Id, autorEsAdministrador
            ? $"Usuario '{usuario.Username}' creado y activo"
            : $"Usuario '{usuario.Username}' creado. Debe ser aprobado por un administrador antes de poder entrar.");
    }

    // El administrador aprueba a un usuario para que pueda entrar.
    public async Task<string> AprobarAsync(int id, int administradorId)
    {
        var usuario = await ObtenerAsync(id);

        if (usuario.Aprobado)
            throw ReglaDeNegocioException.Conflicto("Ese usuario ya está aprobado");

        usuario.Aprobar(administradorId);
        await _usuarios.GuardarAsync();

        return $"Usuario '{usuario.Username}' aprobado";
    }

    // Edita el correo, el rol y si está activo.
    public async Task<string> ActualizarAsync(int id, ActualizarUsuarioDto dto)
    {
        var usuario = await ObtenerAsync(id);

        if (usuario.EsAdministrador())
            throw ReglaDeNegocioException.Conflicto("No se pueden modificar usuarios administradores desde aquí");

        await ExigirRolAsync(dto.RolId);

        // Comparo antes de modificar, porque después ya no sabría si cambió.
        bool cambioElRol = usuario.RolId != dto.RolId;
        bool seDesactiva = usuario.Activo && !dto.Activo;

        usuario.Correo = dto.Correo;
        usuario.RolId = dto.RolId;
        usuario.Activo = dto.Activo;

        int cerradas = 0;
        // El token todavía tiene el rol anterior. Cierro sus sesiones para que
        // entre otra vez con el rol nuevo.
        if (cambioElRol || seDesactiva)
            cerradas = await _sesiones.CerrarTodasDeUsuarioAsync(
                usuario.Id, _reloj.Ahora(), cambioElRol ? "cambio de rol" : "desactivado");

        // Se guardan juntos los cambios del usuario y el cierre de sesiones.
        await _usuarios.GuardarAsync();

        return cerradas > 0
            ? $"Usuario actualizado. Se cerraron {cerradas} sesión(es) activa(s)."
            : "Usuario actualizado";
    }

    // Activa o desactiva a un usuario.
    public async Task<string> CambiarEstadoAsync(int id, int administradorId)
    {
        var usuario = await ObtenerAsync(id);

        if (usuario.Id == administradorId)
            throw ReglaDeNegocioException.Conflicto("No puedes desactivarte a ti mismo");

        if (usuario.EsAdministrador() && usuario.Activo
            && await _usuarios.ContarAdministradoresActivosAsync() <= 1)
            throw ReglaDeNegocioException.Conflicto("No puedes desactivar al único administrador activo");

        usuario.Activo = !usuario.Activo;

        int cerradas = 0;
        // Cierro sus sesiones para que no siga entrando con el token que ya tenía.
        if (!usuario.Activo)
            cerradas = await _sesiones.CerrarTodasDeUsuarioAsync(usuario.Id, _reloj.Ahora(), "desactivado");

        await _usuarios.GuardarAsync();

        var estado = usuario.Activo ? "activado" : "desactivado";
        return cerradas > 0
            ? $"Usuario '{usuario.Username}' {estado}. Se cerraron {cerradas} sesión(es)."
            : $"Usuario '{usuario.Username}' {estado}";
    }

    // Quita el bloqueo por intentos fallidos.
    public async Task<string> DesbloquearAsync(int id)
    {
        var usuario = await ObtenerAsync(id);

        if (!usuario.EstaBloqueado(_reloj.Ahora()))
            throw ReglaDeNegocioException.Conflicto("Ese usuario no está bloqueado");

        usuario.Desbloquear();
        await _usuarios.GuardarAsync();

        return $"Usuario '{usuario.Username}' desbloqueado";
    }

    // Sirve, por ejemplo, si alguien pierde el celular con la sesión abierta.
    public async Task<string> CerrarSesionesAsync(int id)
    {
        var usuario = await ObtenerAsync(id);

        int cerradas = await _sesiones.CerrarTodasDeUsuarioAsync(
            usuario.Id, _reloj.Ahora(), "cerrada por administrador");

        if (cerradas == 0)
            throw ReglaDeNegocioException.Conflicto("Ese usuario no tiene sesiones activas");

        await _sesiones.GuardarAsync();

        return $"Se cerraron {cerradas} sesión(es) de '{usuario.Username}'";
    }

    // Si una fila tiene errores, no se importa ninguna.
    public async Task<ResultadoCargaDto> ImportarAsync(Stream archivo, string extension, int administradorId)
    {
        var filas = Importacion.LeerFilas(() => _lector.Leer(archivo, extension));
        var errores = new List<ErrorFilaDto>();

        var repetidos = filas
            .GroupBy(f => f.dto.Username.ToLowerInvariant())
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToHashSet();

        foreach (var (numeroFila, dto) in filas)
        {
            var erroresFila = Importacion.ValidarFormato(dto);

            if (await _usuarios.ExisteUsernameAsync(dto.Username))
                erroresFila.Add("Ese nombre de usuario ya está registrado");

            if (repetidos.Contains(dto.Username.ToLowerInvariant()))
                erroresFila.Add("Ese nombre de usuario está repetido dentro del archivo");

            if (erroresFila.Count > 0)
                errores.Add(new ErrorFilaDto { Fila = numeroFila, Errores = erroresFila });
        }

        if (errores.Count > 0)
            return Importacion.ConErrores(filas.Count, errores);

        foreach (var (_, dto) in filas)
        {
            var usuario = Nuevo(dto, administradorId);
            usuario.Aprobar(administradorId);
            await _usuarios.CrearAsync(usuario);
        }

        return Importacion.Exitosa(filas.Count, $"{filas.Count} usuario(s) importado(s) correctamente");
    }

    // Busca al usuario y lanza un error si no existe.
    private async Task<Usuario> ObtenerAsync(int id) =>
        await _usuarios.ObtenerConRolAsync(id)
            ?? throw ReglaDeNegocioException.NoEncontrado("El usuario no existe");

    // Revisa que el rol exista.
    private async Task ExigirRolAsync(int rolId)
    {
        if (!await _usuarios.ExisteRolAsync(rolId))
            throw ReglaDeNegocioException.NoEncontrado("El rol no existe");
    }

    // Convierte los datos del formulario en un usuario.
    private Usuario Nuevo(CrearUsuarioDto dto, int autorId) => new()
    {
        Username = dto.Username,
        PasswordHash = _claves.Proteger(dto.Password),
        Correo = dto.Correo,
        RolId = dto.RolId,
        Activo = true,
        CreadoPorUsuarioId = autorId
    };
}
