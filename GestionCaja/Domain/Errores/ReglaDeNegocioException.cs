namespace Domain.Errores;

// Tipos de error que puede devolver una regla.
public enum TipoDeError
{
    DatoInvalido,
    NoAutorizado,
    NoPermitido,
    NoEncontrado,
    Conflicto,
    Bloqueado
}

// Se lanza cuando no se cumple una regla. Aquí no se habla de códigos HTTP:
// el Backend decide si responde 400, 404, 409, etc.
public class ReglaDeNegocioException : Exception
{
    public TipoDeError Tipo { get; }

    // Información extra para el usuario. Casi siempre es null.
    public string? Detalle { get; }

    public ReglaDeNegocioException(TipoDeError tipo, string mensaje, string? detalle = null) : base(mensaje)
    {
        Tipo = tipo;
        Detalle = detalle;
    }

    // Atajos para escribir menos.
    public static ReglaDeNegocioException DatoInvalido(string mensaje, string? detalle = null) =>
        new(TipoDeError.DatoInvalido, mensaje, detalle);

    public static ReglaDeNegocioException NoAutorizado(string mensaje) => new(TipoDeError.NoAutorizado, mensaje);
    public static ReglaDeNegocioException NoPermitido(string mensaje) => new(TipoDeError.NoPermitido, mensaje);
    public static ReglaDeNegocioException NoEncontrado(string mensaje) => new(TipoDeError.NoEncontrado, mensaje);
    public static ReglaDeNegocioException Conflicto(string mensaje) => new(TipoDeError.Conflicto, mensaje);
    public static ReglaDeNegocioException Bloqueado(string mensaje) => new(TipoDeError.Bloqueado, mensaje);
}
