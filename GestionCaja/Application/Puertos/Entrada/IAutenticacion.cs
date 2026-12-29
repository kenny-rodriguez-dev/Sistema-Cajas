using Application.Dtos;

namespace Application.Puertos.Entrada;

// Lo que se puede hacer con el inicio de sesión.
public interface IAutenticacion
{
    Task<RespuestaLoginDto> IniciarSesionAsync(LoginDto dto);
    Task CerrarSesionAsync(string jti);
    Task<bool> SesionActivaAsync(string jti);
    Task SolicitarRecuperacionAsync(string correo);
    Task RestablecerPasswordAsync(RestablecerPasswordDto dto);
}
