using Application.Dtos;

namespace Application.Puertos.Entrada;

public interface IAutenticacion
{
    Task<RespuestaLoginDto> IniciarSesionAsync(LoginDto dto);
    Task CerrarSesionAsync(string jti);
    Task<bool> SesionActivaAsync(string jti);
    Task SolicitarRecuperacionAsync(string correo);
    Task RestablecerPasswordAsync(RestablecerPasswordDto dto);
}
