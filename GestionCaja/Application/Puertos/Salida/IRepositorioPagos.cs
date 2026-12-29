using Domain.Entities;

namespace Application.Puertos.Salida;

// Lo que se necesita de la base de datos para los pagos.
public interface IRepositorioPagos
{
    Task<Contrato?> ObtenerContratoConServicioAsync(int contratoId);
    Task<bool> ExistePagoDelPeriodoAsync(int clienteId, string periodo);
    Task<bool> RegistrarAsync(Pago pago);
    Task<List<Pago>> ListarDeClienteAsync(int clienteId);
}