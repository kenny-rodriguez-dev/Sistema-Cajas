namespace Application.Dtos;

// Lo que devuelven los casos de uso cuando la pantalla necesita algo más que un mensaje.

public record CajaDeCajeroDto(int Id, string Nombre, string? OcupadaPor, bool EsMia);

public record MisCajasDto(int? MiSesionCajaId, List<CajaDeCajeroDto> Cajas);

public record ServicioDto(
    int Id, string Nombre, string Descripcion, int VelocidadMbps, decimal Precio, List<string> Equipos);

public record FormaPagoDto(int Id, string Descripcion);

public record TipoAtencionDto(int Id, string Codigo, string Descripcion);

public record ContratoCreadoDto(int Id, string Mensaje, DateTime FechaFin);

public record CambioServicioDto(
    int ContratoAnterior, int ContratoNuevo, string Mensaje, DateTime FechaFinConservada);

public record PagoRegistradoDto(int Id, string Periodo, decimal Monto, string Mensaje);

public record TurnoCreadoDto(int Id, string Codigo, string Mensaje);

public record UsuarioCreadoDto(int Id, string Mensaje);
