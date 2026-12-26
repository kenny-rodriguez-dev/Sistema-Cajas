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
// Procesos del cajero: contratar, pagos, cambio de servicio, cambio de forma
// de pago y cancelación de contrato.
public class ContratosController : ControllerBase
{
    private readonly IRepositorioContratos _repositorio;

    public ContratosController(IRepositorioContratos repositorio) => _repositorio = repositorio;

    private int UsuarioActualId =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    private static ContratoDto AConDto(Contrato c) => new ContratoDto
    {
        Id = c.Id,
        Cliente = $"{c.Cliente.Nombres} {c.Cliente.Apellidos}",
        Identificacion = c.Cliente.Identificacion,
        Servicio = c.Servicio.Nombre,
        VelocidadMbps = c.Servicio.VelocidadMbps,
        Precio = c.Servicio.Precio,
        FormaPago = c.FormaPago.Descripcion,
        Estado = c.Estado,
        FechaInicio = c.FechaInicio,
        FechaFin = c.FechaFin,
        ContratoAnteriorId = c.ContratoAnteriorId
    };

    [HttpGet("servicios")]
    public async Task<IActionResult> ListarServicios()
    {
        var servicios = await _repositorio.ListarServiciosAsync();
        return Ok(servicios.Select(s => new
        {
            s.Id,
            s.Nombre,
            s.Descripcion,
            s.VelocidadMbps,
            s.Precio,
            Equipos = s.Equipos.Where(e => e.Activo).Select(e => e.Nombre)
        }));
    }

    [HttpGet("formas-pago")]
    public async Task<IActionResult> ListarFormasPago()
    {
        var formas = await _repositorio.ListarFormasPagoAsync();
        return Ok(formas.Select(f => new { f.Id, f.Descripcion }));
    }

    [HttpGet("cliente/{clienteId}")]
    public async Task<IActionResult> HistorialDeCliente(int clienteId)
    {
        var contratos = await _repositorio.ListarDeClienteAsync(clienteId);
        // Devuelve todos los contratos del cliente, no solo el actual.
        return Ok(contratos.Select(AConDto));
    }

    [HttpPost]
    public async Task<IActionResult> Contratar(CrearContratoDto dto)
    {
        if (!await _repositorio.ExisteClienteActivoAsync(dto.ClienteId))
            return NotFound(new { mensaje = "El cliente no existe" });

        var servicio = await _repositorio.ObtenerServicioAsync(dto.ServicioId);
        if (servicio is null)
            return NotFound(new { mensaje = "El servicio no existe" });

        if (!await _repositorio.ExisteFormaPagoAsync(dto.FormaPagoId))
            return NotFound(new { mensaje = "La forma de pago no existe" });

        var vigente = await _repositorio.ObtenerVigenteDeClienteAsync(dto.ClienteId);
        if (vigente is not null)
            return Conflict(new
            {
                mensaje = $"El cliente ya tiene el contrato {vigente.Id} activo. " +
                          "Usa cambio de servicio o cancélalo primero."
            });

        var ahora = DateTime.UtcNow;

        var contrato = new Contrato
        {
            ClienteId = dto.ClienteId,
            ServicioId = dto.ServicioId,
            FormaPagoId = dto.FormaPagoId,
            FechaInicio = ahora,
            FechaFin = ahora.AddMonths(dto.MesesDuracion),
            Estado = "VIG",
            CreadoPorUsuarioId = UsuarioActualId
        };

        if (!await _repositorio.CrearAsync(contrato))
            return Conflict(new { mensaje = "El cliente acaba de recibir otro contrato" });

        return Ok(new { contrato.Id, mensaje = "Contrato creado", contrato.FechaFin });
    }

    [HttpPost("{contratoId}/cambiar-servicio")]
    public async Task<IActionResult> CambiarServicio(int contratoId, CambiarServicioDto dto)
    {
        var actual = await _repositorio.ObtenerConDetalleAsync(contratoId);

        if (actual is null)
            return NotFound(new { mensaje = "El contrato no existe" });

        if (actual.Estado != "VIG" && actual.Estado != "REN")
            return Conflict(new
            {
                mensaje = $"El contrato está en estado {actual.Estado} y no se puede modificar"
            });

        var nuevoServicio = await _repositorio.ObtenerServicioAsync(dto.NuevoServicioId);
        if (nuevoServicio is null)
            return NotFound(new { mensaje = "El servicio no existe" });

        if (nuevoServicio.Id == actual.ServicioId)
            return BadRequest(new { mensaje = "El cliente ya tiene ese servicio" });

        // El contrato anterior no se edita: queda como sustituido y se crea uno nuevo.
        var contratoNuevo = new Contrato
        {
            ClienteId = actual.ClienteId,
            ServicioId = nuevoServicio.Id,
            FormaPagoId = actual.FormaPagoId,

            FechaInicio = DateTime.UtcNow,

            // La fecha fin se copia del contrato anterior, porque el plazo no cambia.
            FechaFin = actual.FechaFin,

            Estado = "REN",  // renovación
            ContratoAnteriorId = actual.Id,
            CreadoPorUsuarioId = UsuarioActualId
        };

        // Los dos cambios se guardan en una sola transacción.
        bool exito = await _repositorio.SustituirAsync(actual, contratoNuevo);

        if (!exito)
            return Conflict(new { mensaje = "No se pudo completar el cambio de servicio" });

        string direccion = nuevoServicio.VelocidadMbps > actual.Servicio.VelocidadMbps
            ? "mayor" : "menor";

        return Ok(new
        {
            contratoAnterior = actual.Id,
            contratoNuevo = contratoNuevo.Id,
            mensaje = $"Cambio a servicio de {direccion} velocidad " +
                      $"({actual.Servicio.VelocidadMbps} → {nuevoServicio.VelocidadMbps} Mbps)",
            fechaFinConservada = contratoNuevo.FechaFin
        });
    }

    [HttpPost("{contratoId}/cambiar-forma-pago")]
    public async Task<IActionResult> CambiarFormaPago(int contratoId, CambiarFormaPagoDto dto)
    {
        var contrato = await _repositorio.ObtenerConDetalleAsync(contratoId);

        if (contrato is null)
            return NotFound(new { mensaje = "El contrato no existe" });

        if (contrato.Estado != "VIG" && contrato.Estado != "REN")
            return Conflict(new { mensaje = "El contrato no está activo" });

        if (!await _repositorio.ExisteFormaPagoAsync(dto.NuevaFormaPagoId))
            return NotFound(new { mensaje = "La forma de pago no existe" });

        contrato.FormaPagoId = dto.NuevaFormaPagoId;
        // Aquí sí se edita el contrato, porque la forma de pago no cambia
        // el servicio ni el precio.
        await _repositorio.GuardarAsync();

        return Ok(new { mensaje = "Forma de pago actualizada" });
    }

    [HttpPost("{contratoId}/cancelar")]
    public async Task<IActionResult> Cancelar(int contratoId)
    {
        var contrato = await _repositorio.ObtenerConDetalleAsync(contratoId);

        if (contrato is null)
            return NotFound(new { mensaje = "El contrato no existe" });

        if (contrato.Estado == "CAN")
            return Conflict(new { mensaje = "El contrato ya está cancelado" });

        if (contrato.Estado == "SUS")
            return Conflict(new { mensaje = "Ese contrato fue sustituido; cancela el vigente" });

        var ahora = DateTime.UtcNow;

        contrato.Estado = "CAN";
        contrato.FechaCancelacion = ahora;
        // Al cancelar cambia el estado y la fecha fin pasa a ser la de hoy.
        contrato.FechaFin = ahora;

        await _repositorio.GuardarAsync();

        return Ok(new { mensaje = "Contrato cancelado", fechaFin = contrato.FechaFin });
    }
}