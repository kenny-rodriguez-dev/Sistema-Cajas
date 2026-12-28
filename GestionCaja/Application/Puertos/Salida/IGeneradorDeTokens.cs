using Domain.Entities;

namespace Application.Puertos.Salida;

public interface IGeneradorDeTokens
{
    // El Jti identifica al token y se guarda en la sesión.
    (string token, DateTime expira, string jti) GenerarToken(Usuario usuario);
}
