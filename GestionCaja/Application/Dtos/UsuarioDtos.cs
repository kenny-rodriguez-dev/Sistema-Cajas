using System.ComponentModel.DataAnnotations;

namespace Application.Dtos;

// Datos para crear un usuario.
public class CrearUsuarioDto
{
    // De 8 a 20 caracteres, con letras y al menos un número, sin símbolos.
    [Required(ErrorMessage = "El nombre de usuario es obligatorio")]
    [StringLength(20, MinimumLength = 8,
        ErrorMessage = "Debe tener entre 8 y 20 caracteres")]
    [RegularExpression(@"^(?=.*[0-9])(?=.*[a-zA-Z])[a-zA-Z0-9]+$",
        ErrorMessage = "Solo letras y números, y debe tener al menos uno de cada uno")]
    public string Username { get; set; } = string.Empty;

    // De 8 a 30 caracteres, con al menos un número y una mayúscula.
    [Required(ErrorMessage = "La contraseña es obligatoria")]
    [StringLength(30, MinimumLength = 8,
        ErrorMessage = "Debe tener entre 8 y 30 caracteres")]
    [RegularExpression(@"^(?=.*[0-9])(?=.*[A-Z]).+$",
        ErrorMessage = "Debe tener al menos un número y una mayúscula")]
    // Aquí sí se permiten símbolos.
    public string Password { get; set; } = string.Empty;

    [Required]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
    [StringLength(120)]
    public string Correo { get; set; } = string.Empty;

    // 2 = Gestor, 3 = Cajero. Un administrador no se puede crear desde la API.
    [Required]
    [Range(2, 3, ErrorMessage = "Solo se pueden crear usuarios Gestor o Cajero")]
    public int RolId { get; set; }
}

// El nombre de usuario y la contraseña no se editan aquí.
public class ActualizarUsuarioDto
{
    [Required]
    [EmailAddress]
    [StringLength(120)]
    public string Correo { get; set; } = string.Empty;

    [Required]
    [Range(2, 3)]
    public int RolId { get; set; }

    public bool Activo { get; set; }
}

// El hash de la contraseña no se devuelve.
public class UsuarioListaDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public int RolId { get; set; }
    public bool Activo { get; set; }
    public bool Aprobado { get; set; }
    public DateTime FechaCreacion { get; set; }
    public string? CreadoPor { get; set; }
    public DateTime? BloqueadoHasta { get; set; }
    // Dispositivos conectados en este momento.
    public int SesionesActivas { get; set; }
}