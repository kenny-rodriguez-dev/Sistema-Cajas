using Application.Dtos;
using Application.Puertos.Entrada;
using Application.Puertos.Salida;
using Domain.Entities;
using Domain.Errores;

namespace Application.CasosDeUso;

// Crear, atender y cancelar turnos.
public class GestionTurnos : IGestionTurnos
{
    private readonly IRepositorioTurnos _turnos;
    private readonly IRepositorioCajas _cajas;
    private readonly TimeProvider _reloj;

    public GestionTurnos(IRepositorioTurnos turnos, IRepositorioCajas cajas, TimeProvider reloj)
    {
        _turnos = turnos;
        _cajas = cajas;
        _reloj = reloj;
    }

    // El gestor crea un turno para una caja.
    public async Task<TurnoCreadoDto> CrearAsync(CrearTurnoDto dto, int gestorId)
    {
        if (await _cajas.ObtenerAsync(dto.CajaId) is null)
            throw ReglaDeNegocioException.NoEncontrado("La caja no existe");

        var tipo = await _turnos.ObtenerTipoAsync(dto.TipoAtencionId)
            ?? throw ReglaDeNegocioException.NoEncontrado("El tipo de atención no existe");

        var hoy = _reloj.Hoy();
        int numero = await _turnos.SiguienteNumeroAsync(tipo.Id, hoy);

        var turno = new Turno
        {
            Codigo = Turno.CrearCodigo(tipo.Codigo, numero),
            TipoAtencionId = tipo.Id,
            CajaId = dto.CajaId,
            AsignadoPorUsuarioId = gestorId,
            Fecha = hoy,
            Estado = "PEN"
        };

        await _turnos.CrearAsync(turno);

        return new TurnoCreadoDto(turno.Id, turno.Codigo, $"Turno {turno.Codigo} generado");
    }

    // Sin cajaId trae los turnos de todas las cajas.
    public async Task<List<TurnoDto>> ListarDelDiaAsync(int? cajaId) =>
        (await _turnos.ListarDelDiaAsync(_reloj.Hoy(), cajaId))
            .Select(t => new TurnoDto
            {
                Id = t.Id,
                Codigo = t.Codigo,
                TipoAtencion = t.TipoAtencion.Descripcion,
                Caja = t.Caja.Nombre,
                Estado = t.Estado,
                FechaHoraEmision = t.FechaHoraEmision,
                AtendidoPor = t.AtendidoPorUsuario?.Username
            })
            .ToList();

    // El cajero marca el turno como atendido.
    public async Task<string> AtenderAsync(int turnoId, int cajeroId)
    {
        // Solo puede atender si tiene una caja abierta.
        var miSesion = await _cajas.ObtenerSesionAbiertaDeUsuarioAsync(cajeroId)
            ?? throw ReglaDeNegocioException.Conflicto("Debes abrir una sesión de caja antes de atender turnos");

        var turno = await _turnos.ObtenerPendienteAsync(turnoId)
            ?? throw ReglaDeNegocioException.NoEncontrado("El turno no existe o ya fue atendido");

        if (turno.CajaId != miSesion.CajaId)
            throw ReglaDeNegocioException.NoPermitido("Ese turno pertenece a otra caja");

        turno.Atender(cajeroId, _reloj.Ahora());
        await _turnos.GuardarAsync();

        return turno.Codigo;
    }

    // Sirve cuando el cliente se va o el turno se creó por error. Solo se cancelan los pendientes.
    public async Task<string> CancelarAsync(int turnoId)
    {
        var turno = await _turnos.ObtenerPendienteAsync(turnoId)
            ?? throw ReglaDeNegocioException.NoEncontrado("El turno no existe o ya no está pendiente");

        turno.Cancelar();
        await _turnos.GuardarAsync();

        return turno.Codigo;
    }

    public async Task<List<TipoAtencionDto>> ListarTiposAsync() =>
        (await _turnos.ListarTiposAsync())
            .Select(t => new TipoAtencionDto(t.Id, t.Codigo, t.Descripcion))
            .ToList();
}
