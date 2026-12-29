using Application.Dtos;

namespace Application.Puertos.Salida;

// Lee usuarios desde un Excel o un CSV.
public interface ILectorUsuariosArchivo
{
    List<(int fila, CrearUsuarioDto dto)> Leer(Stream contenido, string extension);
}