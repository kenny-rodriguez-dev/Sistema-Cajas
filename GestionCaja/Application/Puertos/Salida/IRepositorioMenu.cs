using Application.Dtos;

namespace Application.Puertos.Salida;

public interface IRepositorioMenu
{
    Task<List<OpcionMenuDto>> ListarPorRolAsync(string rol);
}
