namespace Application.Puertos.Salida;

// Crea y revisa el token del enlace para cambiar la contraseña.
public interface IServicioRecuperacion
{
    (string tokenPlano, string tokenHash) GenerarToken();
    bool VerificarToken(string tokenPlano, string tokenHash);
}