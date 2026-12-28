namespace Application.CasosDeUso;

// TimeProvider es la clase de .NET para pedir la hora. La uso en vez de DateTime.UtcNow
// para que en las pruebas se pueda adelantar el reloj.
internal static class Reloj
{
    public static DateTime Ahora(this TimeProvider reloj) => reloj.GetUtcNow().UtcDateTime;
    public static DateOnly Hoy(this TimeProvider reloj) => DateOnly.FromDateTime(reloj.Ahora());
}
