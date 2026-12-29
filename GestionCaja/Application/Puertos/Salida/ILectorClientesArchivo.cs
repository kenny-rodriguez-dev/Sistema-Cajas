using Application.Dtos;

namespace Application.Puertos.Salida;

// Lee clientes desde un Excel o un CSV.
public interface ILectorClientesArchivo
{
    // Devuelve el número de fila y sus datos. Usa el mismo DTO que el formulario
    // para que las validaciones sean iguales.
    List<(int fila, CrearClienteDto dto)> Leer(Stream contenido, string extension);
}