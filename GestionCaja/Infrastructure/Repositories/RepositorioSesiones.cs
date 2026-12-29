using Microsoft.EntityFrameworkCore;
using Application.Puertos.Salida;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

// Consultas de las sesiones.
public class RepositorioSesiones : IRepositorioSesiones
{
    private readonly AppDbContext _contexto;

    public RepositorioSesiones(AppDbContext contexto) => _contexto = contexto;

    public async Task CrearAsync(SesionUsuario sesion)
    {
        _contexto.SesionesUsuario.Add(sesion);
        await _contexto.SaveChangesAsync();
    }

    // Es la misma regla de EstaActiva(), pero EF no puede pasar ese método a SQL.
    public async Task<bool> EstaActivaAsync(string jti, DateTime ahora) =>
        await _contexto.SesionesUsuario.AnyAsync(s =>
            s.Jti == jti && s.FechaCierre == null && s.FechaExpiracion > ahora);

    public async Task<SesionUsuario?> ObtenerPorJtiAsync(string jti) =>
        await _contexto.SesionesUsuario.FirstOrDefaultAsync(s => s.Jti == jti);

    // No guarda los cambios. El SaveChanges lo hace quien llama a este método,
    // para guardar todo junto.
    public async Task<int> CerrarTodasDeUsuarioAsync(int usuarioId, DateTime ahora, string motivo)
    {
        var activas = await _contexto.SesionesUsuario
            .Where(s => s.UsuarioId == usuarioId && s.FechaCierre == null && s.FechaExpiracion > ahora)
            .ToListAsync();

        foreach (var sesion in activas)
            sesion.Cerrar(ahora, motivo);

        return activas.Count;
    }

    // Una sola consulta para todos los usuarios.
    public async Task<Dictionary<int, int>> ContarActivasPorUsuarioAsync(DateTime ahora) =>
        await _contexto.SesionesUsuario
            .Where(s => s.FechaCierre == null && s.FechaExpiracion > ahora)
            .GroupBy(s => s.UsuarioId)
            .Select(g => new { UsuarioId = g.Key, Cantidad = g.Count() })
            .ToDictionaryAsync(x => x.UsuarioId, x => x.Cantidad);

    public async Task GuardarAsync() => await _contexto.SaveChangesAsync();
}