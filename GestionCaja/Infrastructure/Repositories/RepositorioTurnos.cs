using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Application.Puertos.Salida;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

// Consultas de los turnos.
public class RepositorioTurnos : IRepositorioTurnos
{
    private readonly AppDbContext _contexto;

    public RepositorioTurnos(AppDbContext contexto) => _contexto = contexto;

    public async Task<int> SiguienteNumeroAsync(int tipoAtencionId, DateOnly fecha)
    {
        // Llama al stored procedure que entrega el número.
        var parametroNumero = new SqlParameter
        {
            ParameterName = "@Numero",
            SqlDbType = SqlDbType.Int,
            Direction = ParameterDirection.Output
        };

        // Uso SqlParameter para evitar inyección SQL.
        await _contexto.Database.ExecuteSqlRawAsync(
            "EXEC sp_SiguienteNumeroTurno @TipoAtencionId, @Fecha, @Numero OUTPUT",
            new SqlParameter("@TipoAtencionId", tipoAtencionId),
            new SqlParameter("@Fecha", fecha.ToDateTime(TimeOnly.MinValue)),
            parametroNumero
        );

        return (int)parametroNumero.Value;
    }

    public async Task<TipoAtencion?> ObtenerTipoAsync(int tipoAtencionId) =>
        await _contexto.TiposAtencion
            .FirstOrDefaultAsync(t => t.Id == tipoAtencionId && t.Activo);

    public async Task<List<TipoAtencion>> ListarTiposAsync() =>
    await _contexto.TiposAtencion.Where(t => t.Activo).OrderBy(t => t.Codigo).ToListAsync();

    public async Task CrearAsync(Turno turno)
    {
        _contexto.Turnos.Add(turno);
        await _contexto.SaveChangesAsync();
    }

    // Sin cajaId trae los turnos de todas las cajas.
    public async Task<List<Turno>> ListarDelDiaAsync(DateOnly fecha, int? cajaId) =>
        await _contexto.Turnos
            .Include(t => t.TipoAtencion)
            .Include(t => t.Caja)
            .Include(t => t.AtendidoPorUsuario)
            .Where(t => t.Fecha == fecha)
            .Where(t => cajaId == null || t.CajaId == cajaId)
            .OrderBy(t => t.Codigo)
            .ToListAsync();

    public async Task<Turno?> ObtenerPendienteAsync(int turnoId) =>
        await _contexto.Turnos
            .FirstOrDefaultAsync(t => t.Id == turnoId && t.Estado == "PEN");

    public async Task GuardarAsync() => await _contexto.SaveChangesAsync();

    // Se usa en la pantalla de bienvenida.
    public async Task<int> ContarAtendidosDelDiaAsync(DateOnly fecha, int? usuarioId) =>
        await _contexto.Turnos
            .Where(t => t.Fecha == fecha && t.Estado == "ATE")
            .Where(t => usuarioId == null || t.AtendidoPorUsuarioId == usuarioId)
            .CountAsync();
}