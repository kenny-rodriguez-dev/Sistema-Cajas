using Microsoft.EntityFrameworkCore;
using Application.Puertos.Salida;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

// Consultas de las cajas.
public class RepositorioCajas : IRepositorioCajas
{
    private readonly AppDbContext _contexto;

    public RepositorioCajas(AppDbContext contexto) => _contexto = contexto;

    public async Task<List<Caja>> ListarConDetalleAsync() =>
        await _contexto.Cajas
            .Where(c => c.Activo)
            .Include(c => c.Asignaciones).ThenInclude(a => a.Usuario)
            .Include(c => c.Sesiones.Where(s => s.FechaCierre == null)).ThenInclude(s => s.Usuario)
            .ToListAsync();

    public async Task<List<Caja>> ListarDeCajeroAsync(int usuarioId) =>
    await _contexto.Cajas
        .Where(c => c.Activo && c.Asignaciones.Any(a => a.UsuarioId == usuarioId))
        .Include(c => c.Sesiones.Where(s => s.FechaCierre == null))
            .ThenInclude(s => s.Usuario)
        .OrderBy(c => c.Nombre)
        .ToListAsync();

    public async Task<Caja?> ObtenerAsync(int cajaId) =>
        await _contexto.Cajas.FirstOrDefaultAsync(c => c.Id == cajaId && c.Activo);

    public async Task<Usuario?> ObtenerUsuarioAsync(int usuarioId) =>
        await _contexto.Usuarios.Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Id == usuarioId && u.Activo);

    public async Task<int> ContarAsignadosAsync(int cajaId) =>
        await _contexto.AsignacionesCaja.CountAsync(a => a.CajaId == cajaId);

    public async Task<bool> EstaAsignadoAsync(int cajaId, int usuarioId) =>
        await _contexto.AsignacionesCaja.AnyAsync(a => a.CajaId == cajaId && a.UsuarioId == usuarioId);

    public async Task AsignarAsync(AsignacionCaja asignacion)
    {
        _contexto.AsignacionesCaja.Add(asignacion);
        await _contexto.SaveChangesAsync();
    }

    public async Task<SesionCaja?> ObtenerSesionAbiertaDeUsuarioAsync(int usuarioId) =>
        await _contexto.SesionesCaja
            .FirstOrDefaultAsync(s => s.UsuarioId == usuarioId && s.FechaCierre == null);

    public async Task<bool> HaySesionAbiertaEnCajaAsync(int cajaId) =>
        await _contexto.SesionesCaja.AnyAsync(s => s.CajaId == cajaId && s.FechaCierre == null);

    public async Task<bool> AbrirSesionAsync(SesionCaja sesion)
    {
        try
        {
            _contexto.SesionesCaja.Add(sesion);
            await _contexto.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            // Otro cajero abrió la caja en ese mismo momento y el índice único rechazó
            // esta sesión. Limpio el contexto para no guardar otra vez la misma fila.
            _contexto.ChangeTracker.Clear();

            return false;
        }
    }

    public async Task CerrarSesionAsync(SesionCaja sesion)
    {
        sesion.FechaCierre = DateTime.UtcNow;
        await _contexto.SaveChangesAsync();
    }

    public async Task QuitarAsignacionAsync(int cajaId, int usuarioId)
    {
        var asignacion = await _contexto.AsignacionesCaja
            .FirstOrDefaultAsync(a => a.CajaId == cajaId && a.UsuarioId == usuarioId);

        if (asignacion is not null)
        {
            // Aquí sí se borra la fila, porque es solo un permiso. El historial de
            // quién usó la caja está en SesionesCaja.
            _contexto.AsignacionesCaja.Remove(asignacion);
            await _contexto.SaveChangesAsync();
        }
    }
}