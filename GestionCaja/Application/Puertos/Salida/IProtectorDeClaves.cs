namespace Application.Puertos.Salida;

public interface IProtectorDeClaves
{
    string Proteger(string clave);
    bool Coincide(string clave, string hash);
}
