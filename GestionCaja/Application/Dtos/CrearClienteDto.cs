using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

// Reglas para registrar un cliente.
public class CrearClienteDto
{
    [Required(ErrorMessage = "Los nombres son obligatorios")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "Los nombres deben tener entre 2 y 50 caracteres")]
    public string Nombres { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "Los apellidos deben tener entre 2 y 50 caracteres")]
    public string Apellidos { get; set; } = string.Empty;

    // Entre 10 y 13 dígitos, solo números.
    [Required(ErrorMessage = "La identificación es obligatoria")]
    [StringLength(13, MinimumLength = 10,
        ErrorMessage = "La identificación debe tener entre 10 y 13 dígitos")]
    [RegularExpression(@"^[0-9]+$",
        ErrorMessage = "La identificación solo puede contener números")]
    public string Identificacion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
    [StringLength(120)]
    public string Correo { get; set; } = string.Empty;

    // Solo números, mínimo 10 y tiene que empezar con 09.
    [Required(ErrorMessage = "El teléfono es obligatorio")]
    [StringLength(13, MinimumLength = 10,
        ErrorMessage = "El teléfono debe tener entre 10 y 13 dígitos")]
    [RegularExpression(@"^09[0-9]+$",
        ErrorMessage = "El teléfono debe empezar con 09 y solo contener números")]
    public string Telefono { get; set; } = string.Empty;

    // Entre 20 y 100 caracteres.
    [Required(ErrorMessage = "La dirección es obligatoria")]
    [StringLength(100, MinimumLength = 20,
        ErrorMessage = "La dirección debe tener entre 20 y 100 caracteres")]
    public string Direccion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La referencia de dirección es obligatoria")]
    [StringLength(100, MinimumLength = 20,
        ErrorMessage = "La referencia debe tener entre 20 y 100 caracteres")]
    public string ReferenciaDireccion { get; set; } = string.Empty;
}