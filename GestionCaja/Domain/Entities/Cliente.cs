namespace Domain.Entities;

// Cliente que contrata un servicio de internet.
public class Cliente
{
    public int Id { get; set; }

    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;

    // Es texto y no número para no perder el 0 del inicio.
    public string Identificacion { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string ReferenciaDireccion { get; set; } = string.Empty;

    // Eliminación lógica: false es un cliente dado de baja.
    public bool Activo { get; set; } = true;

    // Se guarda en UTC y se convierte al mostrarla.
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}