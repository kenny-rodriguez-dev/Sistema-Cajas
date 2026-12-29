using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Application.Dtos;
using Application.Puertos.Entrada;

namespace Backend.Controllers;

// Usuarios: crear, aprobar, editar, desactivar e importar.
[Authorize(Roles = "Administrador,Gestor")]
public class UsuariosController : ControladorBase
{
    private readonly IGestionUsuarios _usuarios;

    public UsuariosController(IGestionUsuarios usuarios) => _usuarios = usuarios;

    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await _usuarios.ListarAsync());

    [HttpPost]
    public async Task<IActionResult> Crear(CrearUsuarioDto dto) =>
        Ok(await _usuarios.CrearAsync(dto, UsuarioActualId, RolActual == "Administrador"));

    [HttpPost("{id}/aprobar")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Aprobar(int id) =>
        Ok(new { mensaje = await _usuarios.AprobarAsync(id, UsuarioActualId) });

    [HttpPut("{id}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Actualizar(int id, ActualizarUsuarioDto dto) =>
        Ok(new { mensaje = await _usuarios.ActualizarAsync(id, dto) });

    [HttpPost("{id}/estado")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CambiarEstado(int id) =>
        Ok(new { mensaje = await _usuarios.CambiarEstadoAsync(id, UsuarioActualId) });

    [HttpPost("{id}/desbloquear")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Desbloquear(int id) =>
        Ok(new { mensaje = await _usuarios.DesbloquearAsync(id) });

    [HttpPost("{id}/cerrar-sesiones")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CerrarSesiones(int id) =>
        Ok(new { mensaje = await _usuarios.CerrarSesionesAsync(id) });

    [HttpPost("carga-masiva")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CargaMasiva(IFormFile archivo)
    {
        var extension = RevisarArchivo(archivo);
        using var contenido = archivo.OpenReadStream();
        var resultado = await _usuarios.ImportarAsync(contenido, extension, UsuarioActualId);
        return resultado.Exitoso ? Ok(resultado) : BadRequest(resultado);
    }
}
