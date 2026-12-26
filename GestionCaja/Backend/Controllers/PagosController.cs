using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Application.Dtos;
using Application.Interfaces;
using Domain.Entities;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Cajero")]
public class PagosController : ControllerBase
{
    private readonly IRepositorioPagos _repositorio;
    private readonly IRepositorioCajas _repositorioCajas;

    public PagosController(IRepositorioPagos repositorio, IRepositorioCajas repositorioCajas)
    {
        _repositorio = repositorio;
        _repositorioCajas = repositorioCajas;
    }

    private int UsuarioActualId =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<IActionResult> Registrar(RegistrarPagoDto dto)
    {
        // Para cobrar hay que tener una caja abierta.
        var sesion = await _repositorioCajas.ObtenerSesionAbiertaDeUsuarioAsync(UsuarioActualId);
        if (sesion is null)
            return Conflict(new { mensaje = "Debes abrir una sesión de caja para registrar pagos" });

        // Solo se cobra un contrato activo.
        var contrato = await _repositorio.ObtenerContratoConServicioAsync(dto.ContratoId);
        if (contrato is null)
            return NotFound(new { mensaje = "El contrato no existe" });

        if (contrato.Estado != "VIG" && contrato.Estado != "REN")
            return Conflict(new
            {
                mensaje = $"No se puede cobrar un contrato en estado {contrato.Estado}"
            });

        // Reviso si ese mes ya está pagado.
        if (await _repositorio.ExistePagoDelPeriodoAsync(contrato.ClienteId, dto.Periodo))
            return Conflict(new { mensaje = $"El periodo {dto.Periodo} ya está pagado" });

        var pago = new Pago
        {
            ClienteId = contrato.ClienteId,
            ContratoId = contrato.Id,
            Periodo = dto.Periodo,

            // Precio del servicio en este momento. Si después sube, este pago no cambia.
            Monto = contrato.Servicio.Precio,

            // Forma de pago que tiene el contrato hoy.
            FormaPagoId = contrato.FormaPagoId,

            RegistradoPorUsuarioId = UsuarioActualId
        };

        // El índice único evita el doble cobro si dos cajeros cobran a la vez.
        if (!await _repositorio.RegistrarAsync(pago))
            return Conflict(new { mensaje = $"El periodo {dto.Periodo} acaba de ser pagado" });

        return Ok(new
        {
            pago.Id,
            pago.Periodo,
            pago.Monto,
            mensaje = $"Pago de {dto.Periodo} registrado: ${pago.Monto:F2}"
        });
    }

    [HttpGet("cliente/{clienteId:int}")]
    public async Task<IActionResult> HistorialDeCliente(int clienteId)
    {
        var pagos = await _repositorio.ListarDeClienteAsync(clienteId);

        return Ok(pagos.Select(p => new PagoDto
        {
            Id = p.Id,
            Periodo = p.Periodo,
            Monto = p.Monto,
            FormaPago = p.FormaPago.Descripcion,
            Servicio = p.Contrato.Servicio.Nombre,
            FechaPago = p.FechaPago,
            RegistradoPor = p.RegistradoPorUsuario.Username
        }));
    }
}