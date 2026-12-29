using Microsoft.EntityFrameworkCore;
using Application.Puertos.Salida;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

// Consultas de los pagos.
public class RepositorioPagos : IRepositorioPagos
{
    private readonly AppDbContext _contexto;

    public RepositorioPagos(AppDbContext contexto) => _contexto = contexto;

    // Incluye el servicio porque de ahí sale el precio.
    public async Task<Contrato?> ObtenerContratoConServicioAsync(int contratoId) =>
        await _contexto.Contratos
            .Include(c => c.Servicio)
            .FirstOrDefaultAsync(c => c.Id == contratoId);

    public async Task<bool> ExistePagoDelPeriodoAsync(int clienteId, string periodo) =>
        await _contexto.Pagos.AnyAsync(p => p.ClienteId == clienteId && p.Periodo == periodo);

    public async Task<bool> RegistrarAsync(Pago pago)
    {
        try
        {
            _contexto.Pagos.Add(pago);
            await _contexto.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            _contexto.ChangeTracker.Clear();
            // Otro cajero ya cobró ese mes.
            return false;
        }
    }

    public async Task<List<Pago>> ListarDeClienteAsync(int clienteId) =>
        await _contexto.Pagos
            .Include(p => p.Contrato).ThenInclude(c => c.Servicio)
            .Include(p => p.FormaPago)
            .Include(p => p.RegistradoPorUsuario)
            .Where(p => p.ClienteId == clienteId)
            .OrderByDescending(p => p.Periodo)
            .ToListAsync();
}