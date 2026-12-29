using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Dtos;
using Application.Puertos.Entrada;

namespace Backend.Controllers;

// Pagos: cobrar y ver el historial.
[Authorize(Roles = "Cajero")]
public class PagosController : ControladorBase
{
    private readonly IGestionPagos _pagos;

    public PagosController(IGestionPagos pagos) => _pagos = pagos;

    [HttpPost]
    public async Task<IActionResult> Registrar(RegistrarPagoDto dto) =>
        Ok(await _pagos.RegistrarAsync(dto, UsuarioActualId));

    [HttpGet("cliente/{clienteId:int}")]
    public async Task<IActionResult> HistorialDeCliente(int clienteId) =>
        Ok(await _pagos.HistorialDeClienteAsync(clienteId));
}
