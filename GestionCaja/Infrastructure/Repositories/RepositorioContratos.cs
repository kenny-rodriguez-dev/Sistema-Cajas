using Microsoft.EntityFrameworkCore;
using Application.Puertos.Salida;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

// Consultas de los contratos.
public class RepositorioContratos : IRepositorioContratos
{
    private readonly AppDbContext _contexto;

    public RepositorioContratos(AppDbContext contexto) => _contexto = contexto;

    public async Task<Contrato?> ObtenerVigenteDeClienteAsync(int clienteId) =>
        await _contexto.Contratos
            .Include(c => c.Servicio)
            .Include(c => c.FormaPago)
            .Include(c => c.Cliente)
            .FirstOrDefaultAsync(c => c.ClienteId == clienteId
                                   && (c.Estado == "VIG" || c.Estado == "REN"));

    public async Task<Contrato?> ObtenerConDetalleAsync(int contratoId) =>
        await _contexto.Contratos
            .Include(c => c.Servicio)
            .Include(c => c.FormaPago)
            .Include(c => c.Cliente)
            .FirstOrDefaultAsync(c => c.Id == contratoId);

    public async Task<List<Contrato>> ListarDeClienteAsync(int clienteId) =>
        await _contexto.Contratos
            .Include(c => c.Servicio)
            .Include(c => c.FormaPago)
            .Include(c => c.Cliente)
            .Where(c => c.ClienteId == clienteId)
            .OrderByDescending(c => c.FechaRegistro)
            .ToListAsync();

    public async Task<Servicio?> ObtenerServicioAsync(int servicioId) =>
        await _contexto.Servicios.FirstOrDefaultAsync(s => s.Id == servicioId && s.Activo);

    public async Task<bool> ExisteFormaPagoAsync(int formaPagoId) =>
        await _contexto.FormasPago.AnyAsync(f => f.Id == formaPagoId && f.Activo);

    public async Task<bool> ExisteClienteActivoAsync(int clienteId) =>
        await _contexto.Clientes.AnyAsync(c => c.Id == clienteId && c.Activo);

    public async Task<List<Servicio>> ListarServiciosAsync() =>
        await _contexto.Servicios.Include(s => s.Equipos)
            .Where(s => s.Activo).OrderBy(s => s.VelocidadMbps).ToListAsync();

    public async Task<List<FormaPago>> ListarFormasPagoAsync() =>
        await _contexto.FormasPago.Where(f => f.Activo).ToListAsync();

    public async Task<bool> CrearAsync(Contrato contrato)
    {
        try
        {
            _contexto.Contratos.Add(contrato);
            await _contexto.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            _contexto.ChangeTracker.Clear();
            // El cliente ya tenía un contrato activo.
            return false;
        }
    }

    public async Task<bool> SustituirAsync(Contrato anterior, Contrato nuevo)
    {
        // Las dos escrituras van en una transacción: se guardan las dos o ninguna.
        using var transaccion = await _contexto.Database.BeginTransactionAsync();

        try
        {
            // Primero marco el anterior como sustituido, porque solo puede haber
            // un contrato activo por cliente.
            anterior.Sustituir();
            await _contexto.SaveChangesAsync();

            _contexto.Contratos.Add(nuevo);
            await _contexto.SaveChangesAsync();

            await transaccion.CommitAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            // Si algo falla se deshace todo, para que el cliente no quede sin contrato.
            await transaccion.RollbackAsync();
            _contexto.ChangeTracker.Clear();
            return false;
        }
    }

    public async Task GuardarAsync() => await _contexto.SaveChangesAsync();
}