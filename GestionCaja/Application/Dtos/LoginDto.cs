using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

// Aquí solo reviso que no venga vacío. Si validara el formato, le estaría
// mostrando las reglas de las contraseñas a alguien que no tiene cuenta.
public class LoginDto
{
    [Required(ErrorMessage = "El usuario es obligatorio")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria")]
    public string Password { get; set; } = string.Empty;
}