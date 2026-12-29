using Application.Dtos;
using Application.Puertos.Entrada;
using Application.Puertos.Salida;
using Domain.Entities;
using Domain.Errores;

namespace Application.CasosDeUso;

// Registrar, buscar, editar e importar clientes.
public class GestionClientes : IGestionClientes
{
    private readonly IRepositorioClientes _clientes;
    private readonly ILectorClientesArchivo _lector;

    public GestionClientes(IRepositorioClientes clientes, ILectorClientesArchivo lector)
    {
        _clientes = clientes;
        _lector = lector;
    }

    // Por defecto la pantalla pide solo los activos.
    public async Task<List<ClienteDto>> ListarAsync(bool incluirInactivos) =>
        (await _clientes.ListarAsync(incluirInactivos)).Select(ADto).ToList();

    // Busca por cédula o RUC.
    public async Task<ClienteDto> BuscarAsync(string? identificacion)
    {
        if (string.IsNullOrWhiteSpace(identificacion)
            || identificacion.Length < 10
            || identificacion.Length > 13
            || !identificacion.All(char.IsDigit))
            throw ReglaDeNegocioException.DatoInvalido("La identificación debe tener entre 10 y 13 dígitos");

        // También devuelve inactivos, para reactivar al cliente en vez de
        // registrarlo otra vez.
        var cliente = await _clientes.BuscarPorIdentificacionAsync(identificacion)
            ?? throw ReglaDeNegocioException.NoEncontrado("No hay ningún cliente con esa identificación");

        return ADto(cliente);
    }

    public async Task<ClienteDto> ObtenerAsync(int id) =>
        ADto(await _clientes.ObtenerPorIdAsync(id) ?? throw NoExiste());

    // Registra un cliente, si su identificación no existe todavía.
    public async Task<int> CrearAsync(CrearClienteDto dto)
    {
        if (await _clientes.ExisteIdentificacionAsync(dto.Identificacion))
            throw ReglaDeNegocioException.Conflicto(
                $"Ya existe un cliente con la identificación {dto.Identificacion}");

        var cliente = Nuevo(dto);
        await _clientes.AgregarAsync(cliente);
        return cliente.Id;
    }

    // Edita los datos de un cliente.
    public async Task ActualizarAsync(int id, ActualizarClienteDto dto)
    {
        var cliente = await _clientes.ObtenerParaEditarAsync(id) ?? throw NoExiste();

        // La identificación no se cambia.
        cliente.Nombres = dto.Nombres;
        cliente.Apellidos = dto.Apellidos;
        cliente.Correo = dto.Correo;
        cliente.Telefono = dto.Telefono;
        cliente.Direccion = dto.Direccion;
        cliente.ReferenciaDireccion = dto.ReferenciaDireccion;

        await _clientes.GuardarAsync();
    }

    // Eliminación lógica: no se borra, solo cambia de estado.
    public async Task<bool> CambiarEstadoAsync(int id)
    {
        var cliente = await _clientes.ObtenerParaEditarAsync(id) ?? throw NoExiste();

        // No se puede desactivar a un cliente con contrato activo, porque seguiría
        // generando cobros. Primero hay que cancelar el contrato.
        if (cliente.Activo && await _clientes.TieneContratoActivoAsync(id))
            throw ReglaDeNegocioException.Conflicto(
                "No se puede desactivar: el cliente tiene un contrato vigente. Cancélalo primero.");

        cliente.Activo = !cliente.Activo;
        await _clientes.GuardarAsync();

        return cliente.Activo;
    }

    // Si una fila tiene errores, no se importa ninguna.
    public async Task<ResultadoCargaDto> ImportarAsync(Stream archivo, string extension)
    {
        var filas = Importacion.LeerFilas(() => _lector.Leer(archivo, extension));
        var errores = new List<ErrorFilaDto>();

        var yaExisten = await _clientes.ObtenerIdentificacionesAsync(
            filas.Select(f => f.dto.Identificacion).ToList());

        var repetidas = filas
            .GroupBy(f => f.dto.Identificacion)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToHashSet();

        foreach (var (numeroFila, dto) in filas)
        {
            var erroresFila = Importacion.ValidarFormato(dto);

            if (yaExisten.Contains(dto.Identificacion))
                erroresFila.Add("Esa identificación ya está registrada");

            if (repetidas.Contains(dto.Identificacion))
                erroresFila.Add("Esa identificación está repetida dentro del archivo");

            if (erroresFila.Count > 0)
                errores.Add(new ErrorFilaDto { Fila = numeroFila, Errores = erroresFila });
        }

        if (errores.Count > 0)
            return Importacion.ConErrores(filas.Count, errores);

        await _clientes.AgregarVariosAsync(filas.Select(f => Nuevo(f.dto)).ToList());

        return Importacion.Exitosa(filas.Count, $"{filas.Count} cliente(s) importado(s) correctamente");
    }

    private static ReglaDeNegocioException NoExiste() =>
        ReglaDeNegocioException.NoEncontrado("Cliente no encontrado");

    // Convierte los datos del formulario en un cliente.
    private static Cliente Nuevo(CrearClienteDto dto) => new()
    {
        Nombres = dto.Nombres,
        Apellidos = dto.Apellidos,
        Identificacion = dto.Identificacion,
        Correo = dto.Correo,
        Telefono = dto.Telefono,
        Direccion = dto.Direccion,
        ReferenciaDireccion = dto.ReferenciaDireccion
    };

    // Datos del cliente que se envían a la pantalla.
    private static ClienteDto ADto(Cliente c) => new()
    {
        Id = c.Id,
        Nombres = c.Nombres,
        Apellidos = c.Apellidos,
        Identificacion = c.Identificacion,
        Correo = c.Correo,
        Telefono = c.Telefono,
        Direccion = c.Direccion,
        ReferenciaDireccion = c.ReferenciaDireccion,
        Activo = c.Activo
    };
}
