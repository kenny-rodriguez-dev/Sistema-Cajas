using System.Security.Cryptography;
using Application.Puertos.Salida;

namespace Infrastructure.Services;

// Crea y revisa el token del enlace para cambiar la contraseña.
public class ServicioRecuperacion : IServicioRecuperacion
{
    public (string tokenPlano, string tokenHash) GenerarToken()
    {
        // Uso RandomNumberGenerator porque los números de Random se pueden predecir.
        var bytes = RandomNumberGenerator.GetBytes(32);

        // En hexadecimal, para poder ponerlo en una URL.
        string tokenPlano = Convert.ToHexString(bytes).ToLowerInvariant();

        // En la base se guarda el hash. El token solo va en el enlace.
        string tokenHash = BCrypt.Net.BCrypt.HashPassword(tokenPlano);

        return (tokenPlano, tokenHash);
    }

    public bool VerificarToken(string tokenPlano, string tokenHash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(tokenPlano, tokenHash);
        }
        catch
        {
            // Si el hash está dañado, BCrypt lanza un error. Lo tomo como no válido.
            return false;
        }
    }
}