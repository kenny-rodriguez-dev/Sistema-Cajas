using Application.Dtos;

namespace Application.Puertos.Salida;

// Busca las opciones del menú de un rol.
public interface IRepositorioMenu
{
    Task<List<OpcionMenuDto>> ListarPorRolAsync(string rol);
}
