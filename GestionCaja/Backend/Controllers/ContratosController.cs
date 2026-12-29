using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Dtos;
using Application.Puertos.Entrada;

namespace Backend.Controllers;

// Contratos: crear, cambiar de plan o de forma de pago y cancelar.
[Authorize(Roles = "Cajero")]
public class ContratosController : ControladorBase
{
    private readonly IGestionContratos _contratos;

    public ContratosController(IGestionContratos contratos) => _contratos = contratos;

    [HttpGet("servicios")]
    public async Task<IActionResult> ListarServicios() => Ok(await _contratos.ListarServiciosAsync());

    [HttpGet("formas-pago")]
    public async Task<IActionResult> ListarFormasPago() => Ok(await _contratos.ListarFormasPagoAsync());

    [HttpGet("cliente/{clienteId}")]
    public async Task<IActionResult> HistorialDeCliente(int clienteId) =>
        Ok(await _contratos.HistorialDeClienteAsync(clienteId));

    [HttpPost]
    public async Task<IActionResult> Contratar(CrearContratoDto dto) =>
        Ok(await _contratos.ContratarAsync(dto, UsuarioActualId));

    [HttpPost("{contratoId}/cambiar-servicio")]
    public async Task<IActionResult> CambiarServicio(int contratoId, CambiarServicioDto dto) =>
        Ok(await _contratos.CambiarServicioAsync(contratoId, dto.NuevoServicioId, UsuarioActualId));

    [HttpPost("{contratoId}/cambiar-forma-pago")]
    public async Task<IActionResult> CambiarFormaPago(int contratoId, CambiarFormaPagoDto dto)
    {
        await _contratos.CambiarFormaPagoAsync(contratoId, dto.NuevaFormaPagoId);
        return Ok(new { mensaje = "Forma de pago actualizada" });
    }

    [HttpPost("{contratoId}/cancelar")]
    public async Task<IActionResult> Cancelar(int contratoId)
    {
        var fechaFin = await _contratos.CancelarAsync(contratoId);
        return Ok(new { mensaje = "Contrato cancelado", fechaFin });
    }
}
