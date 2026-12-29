using ClosedXML.Excel;
using Application.Dtos;
using Application.Puertos.Salida;

namespace Infrastructure.Services;

// Lee los clientes de un Excel o de un CSV.
public class LectorClientesExcel : ILectorClientesArchivo
{
    public List<(int fila, CrearClienteDto dto)> Leer(Stream contenido, string extension)
    {
        return extension == ".csv"
            ? LeerCsv(contenido)
            : LeerExcel(contenido);
    }

    private static List<(int, CrearClienteDto)> LeerExcel(Stream contenido)
    {
        var resultado = new List<(int, CrearClienteDto)>();

        using var libro = new XLWorkbook(contenido);

        var hoja = libro.Worksheet(1);

        // Salto la primera fila, que son los encabezados.
        var filas = hoja.RangeUsed()?.RowsUsed().Skip(1);

        if (filas is null) return resultado;

        foreach (var fila in filas)
        {
            resultado.Add((
                // Número de fila como se ve en Excel.
                fila.RowNumber(),

                new CrearClienteDto
                {
                    Nombres = Celda(fila, 1),
                    Apellidos = Celda(fila, 2),
                    Identificacion = Celda(fila, 3),
                    Correo = Celda(fila, 4),
                    Telefono = Celda(fila, 5),
                    Direccion = Celda(fila, 6),
                    ReferenciaDireccion = Celda(fila, 7)
                }
            ));
        }

        return resultado;
    }

    // GetString funciona aunque la cédula esté guardada como número.
    private static string Celda(IXLRangeRow fila, int columna) =>
        fila.Cell(columna).GetString().Trim();

    private static List<(int, CrearClienteDto)> LeerCsv(Stream contenido)
    {
        var resultado = new List<(int, CrearClienteDto)>();
        using var lector = new StreamReader(contenido);

        int numeroFila = 0;
        string? linea;

        while ((linea = lector.ReadLine()) is not null)
        {
            numeroFila++;
            if (numeroFila == 1) continue;  // encabezados
            if (string.IsNullOrWhiteSpace(linea)) continue;

            // Excel en español exporta el CSV con punto y coma.
            // No soporta un punto y coma dentro de un campo.
            var partes = linea.Split(';');

            if (partes.Length < 7) continue;

            resultado.Add((numeroFila, new CrearClienteDto
            {
                Nombres = partes[0].Trim(),
                Apellidos = partes[1].Trim(),
                Identificacion = partes[2].Trim(),
                Correo = partes[3].Trim(),
                Telefono = partes[4].Trim(),
                Direccion = partes[5].Trim(),
                ReferenciaDireccion = partes[6].Trim()
            }));
        }

        return resultado;
    }
}