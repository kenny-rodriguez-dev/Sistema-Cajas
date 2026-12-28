using Application.Puertos.Salida;

namespace Infrastructure.Services;

// BCrypt guarda un hash con salt. La contraseña original no se puede recuperar.
public class ProtectorDeClaves : IProtectorDeClaves
{
    public string Proteger(string clave) => BCrypt.Net.BCrypt.HashPassword(clave);

    public bool Coincide(string clave, string hash) => BCrypt.Net.BCrypt.Verify(clave, hash);
}
