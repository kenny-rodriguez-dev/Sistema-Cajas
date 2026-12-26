namespace Application.Dtos;

// Solo lo que necesita el menú: el texto y la ruta.
public class OpcionMenuDto
{
    public string Etiqueta { get; set; } = string.Empty;
    public string Ruta { get; set; } = string.Empty;
}