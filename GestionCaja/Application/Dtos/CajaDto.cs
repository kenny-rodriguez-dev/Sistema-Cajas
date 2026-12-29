namespace Application.Dtos;

// Cajero que puede usar la caja.
public class CajeroAsignadoDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
}

// Caja con sus cajeros.
public class CajaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    // Se manda también el Id porque la pantalla lo necesita para quitar al cajero.
    public List<CajeroAsignadoDto> CajerosAsignados { get; set; } = new();

    public string? OcupadaPor { get; set; }
}