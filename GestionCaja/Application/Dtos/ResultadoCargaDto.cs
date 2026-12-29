namespace Application.Dtos;

// Error de una fila del archivo.
public class ErrorFilaDto
{
    // Número de fila como se ve en Excel, para encontrar el error rápido.
    public int Fila { get; set; }

    public List<string> Errores { get; set; } = new();
}

// Resultado de importar un archivo.
public class ResultadoCargaDto
{
    public bool Exitoso { get; set; }
    public int FilasLeidas { get; set; }
    public int FilasImportadas { get; set; }
    public List<ErrorFilaDto> Errores { get; set; } = new();
    public string Mensaje { get; set; } = string.Empty;
}