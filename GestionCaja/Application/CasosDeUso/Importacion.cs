using System.ComponentModel.DataAnnotations;
using Application.Dtos;
using Domain.Errores;

namespace Application.CasosDeUso;

// Pasos que se repiten al cargar clientes o usuarios desde un archivo.
internal static class Importacion
{
    // Lee el archivo y avisa si no se puede abrir.
    public static List<(int fila, T dto)> LeerFilas<T>(Func<List<(int fila, T dto)>> leer)
    {
        List<(int fila, T dto)> filas;
        try
        {
            filas = leer();
        }
        catch (Exception ex)
        {
            throw ReglaDeNegocioException.DatoInvalido("No se pudo leer el archivo", ex.Message);
        }

        if (filas.Count == 0)
            throw ReglaDeNegocioException.DatoInvalido("El archivo no tiene filas de datos");

        return filas;
    }

    // Usa las mismas reglas del formulario.
    public static List<string> ValidarFormato(object dto)
    {
        var resultados = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), resultados, validateAllProperties: true);
        return resultados.Select(r => r.ErrorMessage ?? "Dato inválido").ToList();
    }

    // Respuesta cuando hay filas con errores.
    public static ResultadoCargaDto ConErrores(int leidas, List<ErrorFilaDto> errores) => new()
    {
        Exitoso = false,
        FilasLeidas = leidas,
        FilasImportadas = 0,
        Errores = errores,
        Mensaje = $"Se encontraron errores en {errores.Count} fila(s). No se importó ningún registro."
    };

    // Respuesta cuando todo se guardó.
    public static ResultadoCargaDto Exitosa(int cantidad, string mensaje) => new()
    {
        Exitoso = true,
        FilasLeidas = cantidad,
        FilasImportadas = cantidad,
        Mensaje = mensaje
    };
}
