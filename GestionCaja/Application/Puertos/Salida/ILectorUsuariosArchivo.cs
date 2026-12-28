using Application.Dtos;

namespace Application.Puertos.Salida;

public interface ILectorUsuariosArchivo
{
    List<(int fila, CrearUsuarioDto dto)> Leer(Stream contenido, string extension);
}