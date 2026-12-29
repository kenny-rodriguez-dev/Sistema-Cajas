using Application.Dtos;
using Application.Puertos.Entrada;
using Application.Puertos.Salida;
using Domain.Entities;
using Domain.Errores;

namespace Application.CasosDeUso;

// Asignar cajeros, abrir y cerrar cajas.
public class GestionCajas : IGestionCajas
{
    private readonly IRepositorioCajas _cajas;

    public GestionCajas(IRepositorioCajas cajas) => _cajas = cajas;

    // Todas las cajas con sus cajeros.
    public async Task<List<CajaDto>> ListarAsync()
    {
        var cajas = await _cajas.ListarConDetalleAsync();

        return cajas.Select(c => new CajaDto
        {
            Id = c.Id,
            Nombre = c.Nombre,
            // El Id del cajero se usa en el botón de quitar.
            CajerosAsignados = c.Asignaciones
                .Select(a => new CajeroAsignadoDto { Id = a.UsuarioId, Username = a.Usuario.Username })
                .ToList(),
            OcupadaPor = c.Sesiones.FirstOrDefault()?.Usuario.Username
        }).ToList();
    }

    // Da permiso a un cajero para usar una caja.
    public async Task<string> AsignarCajeroAsync(int cajaId, int cajeroId)
    {
        var caja = await _cajas.ObtenerAsync(cajaId)
            ?? throw ReglaDeNegocioException.NoEncontrado("La caja no existe");

        var usuario = await _cajas.ObtenerUsuarioAsync(cajeroId)
            ?? throw ReglaDeNegocioException.NoEncontrado("El usuario no existe");

        if (usuario.Rol.Nombre != "Cajero")
            throw ReglaDeNegocioException.DatoInvalido("Solo se pueden asignar usuarios con rol Cajero");

        if (await _cajas.EstaAsignadoAsync(cajaId, cajeroId))
            throw ReglaDeNegocioException.Conflicto("Ese cajero ya está asignado a esta caja");

        if (await _cajas.ContarAsignadosAsync(cajaId) >= Caja.MaximoCajeros)
            throw ReglaDeNegocioException.Conflicto(
                $"Esta caja ya tiene el máximo de {Caja.MaximoCajeros} cajeros asignados");

        await _cajas.AsignarAsync(new AsignacionCaja { CajaId = cajaId, UsuarioId = cajeroId });

        return $"{usuario.Username} asignado a {caja.Nombre}";
    }

    // Le quita el permiso.
    public async Task QuitarCajeroAsync(int cajaId, int cajeroId)
    {
        if (!await _cajas.EstaAsignadoAsync(cajaId, cajeroId))
            throw ReglaDeNegocioException.NoEncontrado("Ese cajero no está asignado a esta caja");

        var sesion = await _cajas.ObtenerSesionAbiertaDeUsuarioAsync(cajeroId);

        // Si el cajero tiene la caja abierta, primero tiene que cerrarla.
        // Si no, se quedaría con una sesión abierta en una caja que ya no ve.
        if (sesion is not null && sesion.CajaId == cajaId)
            throw ReglaDeNegocioException.Conflicto(
                "No se puede quitar: el cajero tiene esta caja abierta en este momento");

        await _cajas.QuitarAsignacionAsync(cajaId, cajeroId);
    }

    // El cajero abre la caja para empezar a atender.
    public async Task AbrirAsync(int cajaId, int cajeroId)
    {
        if (!await _cajas.EstaAsignadoAsync(cajaId, cajeroId))
            throw ReglaDeNegocioException.NoPermitido("No estás asignado a esta caja");

        var abierta = await _cajas.ObtenerSesionAbiertaDeUsuarioAsync(cajeroId);
        if (abierta is not null)
            throw ReglaDeNegocioException.Conflicto($"Ya tienes una sesión abierta en la caja {abierta.CajaId}");

        if (await _cajas.HaySesionAbiertaEnCajaAsync(cajaId))
            throw ReglaDeNegocioException.Conflicto("Otro cajero está operando esta caja");

        if (!await _cajas.AbrirSesionAsync(new SesionCaja { CajaId = cajaId, UsuarioId = cajeroId }))
            throw ReglaDeNegocioException.Conflicto("Otro cajero acaba de tomar esta caja");
    }

    // Cierra la caja que tiene abierta.
    public async Task CerrarAsync(int cajeroId)
    {
        var sesion = await _cajas.ObtenerSesionAbiertaDeUsuarioAsync(cajeroId)
            ?? throw ReglaDeNegocioException.NoEncontrado("No tienes ninguna sesión abierta");

        await _cajas.CerrarSesionAsync(sesion);
    }

    // Las cajas que puede usar un cajero y cuál tiene abierta.
    public async Task<MisCajasDto> ListarDeCajeroAsync(int cajeroId)
    {
        var cajas = await _cajas.ListarDeCajeroAsync(cajeroId);
        var miSesion = await _cajas.ObtenerSesionAbiertaDeUsuarioAsync(cajeroId);

        return new MisCajasDto(
            miSesion?.CajaId,
            cajas.Select(c => new CajaDeCajeroDto(
                c.Id,
                c.Nombre,
                c.Sesiones.FirstOrDefault()?.Usuario.Username,
                miSesion is not null && miSesion.CajaId == c.Id)).ToList());
    }
}
