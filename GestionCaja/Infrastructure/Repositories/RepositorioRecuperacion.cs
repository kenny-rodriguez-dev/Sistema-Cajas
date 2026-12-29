using Microsoft.EntityFrameworkCore;
using Application.Puertos.Salida;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

// Consultas de los tokens para cambiar la contraseña.
public class RepositorioRecuperacion : IRepositorioRecuperacion
{
    private readonly AppDbContext _contexto;

    public RepositorioRecuperacion(AppDbContext contexto) => _contexto = contexto;

    // Solo usuarios activos y aprobados.
    public async Task<Usuario?> BuscarPorCorreoAsync(string correo) =>
        await _contexto.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Correo == correo && u.Activo && u.Aprobado);

    public async Task InvalidarTokensDeUsuarioAsync(int usuarioId)
    {
        var vigentes = await _contexto.TokensRecuperacion
            .Where(t => t.UsuarioId == usuarioId && t.FechaUso == null)
            .ToListAsync();

        // Al pedir un token nuevo, los anteriores dejan de servir.
        foreach (var token in vigentes)
            token.FechaUso = DateTime.UtcNow;

        await _contexto.SaveChangesAsync();
    }

    public async Task CrearTokenAsync(TokenRecuperacion token)
    {
        _contexto.TokensRecuperacion.Add(token);
        await _contexto.SaveChangesAsync();
    }

    // BCrypt genera un hash distinto cada vez, por eso no puedo buscar por igualdad.
    // Traigo los vigentes, que son pocos, y los comparo uno por uno.
    public async Task<List<TokenRecuperacion>> ObtenerTokensVigentesAsync() =>
        await _contexto.TokensRecuperacion
            .Include(t => t.Usuario)
            .Where(t => t.FechaUso == null && t.FechaExpiracion > DateTime.UtcNow)
            .ToListAsync();

    public async Task GuardarAsync() => await _contexto.SaveChangesAsync();
}