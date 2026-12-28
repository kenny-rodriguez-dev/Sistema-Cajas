using Domain.Entities;

namespace Application.Puertos.Salida;

// Entrega el enlace para cambiar la contraseña. Hoy se imprime en la consola.
// Para enviarlo por correo solo hay que crear otra clase que cumpla esta interfaz.
public interface INotificadorRecuperacion
{
    Task EnviarEnlaceAsync(Usuario usuario, string token, DateTime expira);
}
