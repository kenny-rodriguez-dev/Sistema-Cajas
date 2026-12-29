using Microsoft.EntityFrameworkCore;
using Application.Dtos;
using Application.Puertos.Salida;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

// Consulta del menú.
public class RepositorioMenu : IRepositorioMenu
{
    private readonly AppDbContext _contexto;

    public RepositorioMenu(AppDbContext contexto) => _contexto = contexto;

    public async Task<List<OpcionMenuDto>> ListarPorRolAsync(string rol) =>
        await _contexto.OpcionesMenuRoles
            .Where(x => x.Rol.Nombre == rol && x.OpcionMenu.Activo)
            .OrderBy(x => x.OpcionMenu.Orden)
            .Select(x => new OpcionMenuDto
            {
                Etiqueta = x.OpcionMenu.Etiqueta,
                Ruta = x.OpcionMenu.Ruta
            })
            .ToListAsync();
}
