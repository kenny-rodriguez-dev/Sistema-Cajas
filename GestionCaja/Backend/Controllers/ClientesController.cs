using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Dtos;
using Application.Puertos.Entrada;

namespace Backend.Controllers;

// Clientes: listar, buscar, crear, editar e importar.
[Authorize(Roles = "Cajero")]
public class ClientesController : ControladorBase
{
    private readonly IGestionClientes _clientes;

    public ClientesController(IGestionClientes clientes) => _clientes = clientes;

    // Por defecto solo trae los activos. Con ?incluirInactivos=true trae todos.
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] bool incluirInactivos = false) =>
        Ok(await _clientes.ListarAsync(incluirInactivos));

    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar([FromQuery] string? identificacion) =>
        Ok(await _clientes.BuscarAsync(identificacion));

    // Con :int no se confunde "buscar" con un id.
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id) => Ok(await _clientes.ObtenerAsync(id));

    [HttpPost]
    public async Task<IActionResult> Crear(CrearClienteDto dto)
    {
        var id = await _clientes.CrearAsync(dto);
        return CreatedAtAction(nameof(ObtenerPorId), new { id }, new { id, mensaje = "Cliente creado correctamente" });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ActualizarClienteDto dto)
    {
        await _clientes.ActualizarAsync(id, dto);
        return Ok(new { mensaje = "Cliente actualizado" });
    }

    [HttpPost("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id)
    {
        bool activo = await _clientes.CambiarEstadoAsync(id);
        return Ok(new { mensaje = $"Cliente {(activo ? "activado" : "desactivado")}" });
    }

    [HttpPost("carga-masiva")]
    public async Task<IActionResult> CargaMasiva(IFormFile archivo)
    {
        var extension = RevisarArchivo(archivo);
        using var contenido = archivo.OpenReadStream();
        var resultado = await _clientes.ImportarAsync(contenido, extension);
        return resultado.Exitoso ? Ok(resultado) : BadRequest(resultado);
    }
}
