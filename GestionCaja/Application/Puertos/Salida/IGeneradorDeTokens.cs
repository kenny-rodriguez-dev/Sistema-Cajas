using Domain.Entities;

namespace Application.Puertos.Salida;

// Crea el token del usuario que entró.
public interface IGeneradorDeTokens
{
    // El Jti identifica al token y se guarda en la sesión.
    (string token, DateTime expira, string jti) GenerarToken(Usuario usuario);
}
