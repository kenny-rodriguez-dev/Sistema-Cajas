using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Application.Dtos;
using Application.Puertos.Salida;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

// Consultas de la bienvenida y del dashboard.
public class RepositorioDashboard : IRepositorioDashboard
{
    private readonly AppDbContext _contexto;

    public RepositorioDashboard(AppDbContext contexto) => _contexto = contexto;

    public async Task<DashboardDto> ObtenerIndicadoresAsync(DateTime desde, DateTime hasta)
    {
        var resultado = new DashboardDto { Desde = desde, Hasta = hasta };

        // Uso ADO.NET porque el procedimiento devuelve tres resultados.
        var conexion = _contexto.Database.GetDbConnection();

        await conexion.OpenAsync();

        try
        {
            using var comando = conexion.CreateCommand();
            comando.CommandText = "sp_IndicadoresDashboard";
            comando.CommandType = System.Data.CommandType.StoredProcedure;

            comando.Parameters.Add(new SqlParameter("@Desde", desde));
            comando.Parameters.Add(new SqlParameter("@Hasta", hasta));

            using var lector = await comando.ExecuteReaderAsync();

            // Usuarios
            // Busco las columnas por nombre, por si cambia el orden en el SQL.
            if (await lector.ReadAsync())
            {
                resultado.Usuarios = new IndicadoresUsuariosDto
                {
                    Total = lector.GetInt32(lector.GetOrdinal("Total")),
                    Activos = lector.GetInt32(lector.GetOrdinal("Activos")),
                    Inactivos = lector.GetInt32(lector.GetOrdinal("Inactivos")),
                    PendientesAprobacion = lector.GetInt32(lector.GetOrdinal("PendientesAprobacion")),
                    Gestores = lector.GetInt32(lector.GetOrdinal("Gestores")),
                    Cajeros = lector.GetInt32(lector.GetOrdinal("Cajeros")),
                    ConSesionActiva = lector.GetInt32(lector.GetOrdinal("ConSesionActiva")),
                    OperandoCaja = lector.GetInt32(lector.GetOrdinal("OperandoCaja")),
                    Bloqueados = lector.GetInt32(lector.GetOrdinal("Bloqueados")),
                };
            }

            // Cajas
            await lector.NextResultAsync();

            while (await lector.ReadAsync())
            {
                resultado.Cajas.Add(new IndicadorCajaDto
                {
                    Caja = lector.GetString(lector.GetOrdinal("Caja")),
                    CajerosAsignados = lector.GetInt32(lector.GetOrdinal("CajerosAsignados")),
                    TurnosAtendidos = lector.GetInt32(lector.GetOrdinal("TurnosAtendidos")),
                    // Viene null si nadie está usando la caja.
                    OcupadaPor = lector.IsDBNull(lector.GetOrdinal("OcupadaPor"))
                                       ? null
                                       : lector.GetString(lector.GetOrdinal("OcupadaPor"))
                });
            }

            // Totales
            await lector.NextResultAsync();

            if (await lector.ReadAsync())
            {
                resultado.TurnosEmitidos = lector.GetInt32(lector.GetOrdinal("TurnosEmitidos"));
                resultado.TurnosAtendidos = lector.GetInt32(lector.GetOrdinal("TurnosAtendidos"));
                resultado.TurnosPendientes = lector.GetInt32(lector.GetOrdinal("TurnosPendientes"));
                resultado.ContratosActivos = lector.GetInt32(lector.GetOrdinal("ContratosActivos"));
            }
        }
        finally
        {
            // Cierro la conexión aunque haya un error.
            await conexion.CloseAsync();
        }

        return resultado;
    }

    public async Task<int> ContarPendientesAprobacionAsync() =>
        await _contexto.Usuarios.CountAsync(u => !u.Aprobado && u.Activo);

    public async Task<int> ContarTurnosAtendidosHoyAsync(DateOnly fecha, string rol, int usuarioId)
    {
        var consulta = _contexto.Turnos
            .Where(t => t.Fecha == fecha && t.Estado == "ATE");

        // Cada rol cuenta turnos distintos.
        consulta = rol switch
        {
            "Cajero" => consulta.Where(t => t.AtendidoPorUsuarioId == usuarioId),
            "Gestor" => consulta.Where(t => t.AsignadoPorUsuarioId == usuarioId),
            _ => consulta
        };

        return await consulta.CountAsync();
    }
}