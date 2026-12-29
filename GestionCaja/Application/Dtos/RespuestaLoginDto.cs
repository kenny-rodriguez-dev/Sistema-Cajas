namespace Application.Dtos;

// Lo que recibe el usuario al entrar.
public class RespuestaLoginDto
{
    public string Token { get; set; } = string.Empty;
    // El rol y el usuario van aparte solo para mostrarlos en pantalla.
    // Los permisos siempre los revisa el backend con el token.
    public string Username { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public DateTime Expira { get; set; }
}