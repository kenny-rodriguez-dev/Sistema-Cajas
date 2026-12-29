namespace Application.Puertos.Salida;

// Cifra las contraseñas y las compara.
public interface IProtectorDeClaves
{
    string Proteger(string clave);
    bool Coincide(string clave, string hash);
}
