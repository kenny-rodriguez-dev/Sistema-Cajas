using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

// Crea los datos de prueba para no empezar con la base vacía.
public static class SembradorDeDatos
{
    // Usuarios de prueba. Son tres cajeros, para probar que una caja solo acepta dos.
    private static readonly (string Username, string Clave, string Correo, int RolId, bool Aprobado)[] UsuariosDePrueba =
    {
        ("admin0001", "Admin1234", "admin@gestioncaja.com", 1, true),
        ("gestor0001", "Gestor1234", "gestor@gestioncaja.com", 2, true),
        ("cajero0001", "Cajero1234", "cajero1@gestioncaja.com", 3, true),
        ("cajero0002", "Cajero1234", "cajero2@gestioncaja.com", 3, true),
        ("cajero0003", "Cajero1234", "cajero3@gestioncaja.com", 3, true),
        ("pendiente0001", "Pendiente1234", "pendiente@gestioncaja.com", 3, false),
    };

    // Clientes inventados: nombres, apellidos, plan que contrataron, forma de pago y meses que ya pagaron.
    private static readonly (string Nombres, string Apellidos, int ServicioId, int FormaPagoId, int MesesPagados)[] ClientesDePrueba =
    {
        ("María Fernanda", "López Ruiz", 2, 1, 3),
        ("Carlos Andrés", "Mendoza Vera", 1, 1, 2),
        ("Lucía Belén", "Torres Cedeño", 3, 2, 3),
        ("Jorge Luis", "Paredes Mora", 1, 3, 1),
        ("Ana Gabriela", "Salazar Pino", 2, 2, 2),
        ("Diego Armando", "Quinde León", 0, 0, 0), // Sin contrato, para probar "Contratar servicio"
    };

    // demo = true es la página publicada: ahí cualquiera puede cambiar los usuarios de prueba,
    // por eso los restaura cada vez que arranca.
    public static async Task SembrarAsync(AppDbContext contexto, bool demo)
    {
        if (demo || !await contexto.Usuarios.AnyAsync())
            await CrearORestaurarUsuariosAsync(contexto);

        if (!await contexto.Clientes.AnyAsync())
            await CrearEjemplosAsync(contexto);
    }

    // Crea los usuarios de prueba, o los deja como al inicio si alguien los cambió.
    private static async Task CrearORestaurarUsuariosAsync(AppDbContext contexto)
    {
        foreach (var (username, clave, correo, rolId, aprobado) in UsuariosDePrueba)
        {
            var usuario = await contexto.Usuarios.FirstOrDefaultAsync(u => u.Username == username);

            if (usuario is null)
            {
                usuario = new Usuario { Username = username };
                contexto.Usuarios.Add(usuario);
            }

            // Solo vuelve a calcular el hash si la contraseña cambió, porque BCrypt es lento a propósito.
            if (usuario.PasswordHash == "" || !BCrypt.Net.BCrypt.Verify(clave, usuario.PasswordHash))
                usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(clave);

            usuario.Correo = correo;
            usuario.RolId = rolId;
            usuario.Activo = true;
            usuario.Aprobado = aprobado;
            usuario.Desbloquear();
        }

        await contexto.SaveChangesAsync();
    }

    // Clientes, contratos, pagos y turnos, para que las pantallas no salgan vacías.
    private static async Task CrearEjemplosAsync(AppDbContext contexto)
    {
        var gestor = await contexto.Usuarios.FirstOrDefaultAsync(u => u.Username == "gestor0001");
        var cajeros = await contexto.Usuarios
            .Where(u => u.Username == "cajero0001" || u.Username == "cajero0002")
            .OrderBy(u => u.Username)
            .ToListAsync();
        if (gestor is null || cajeros.Count < 2) return;

        var ahora = DateTime.UtcNow;
        var precios = await contexto.Servicios.ToDictionaryAsync(s => s.Id, s => s.Precio);

        // Cada cajero en su caja.
        for (var i = 0; i < 2; i++)
        {
            var (cajaId, cajeroId) = (i + 1, cajeros[i].Id);
            if (!await contexto.AsignacionesCaja.AnyAsync(a => a.CajaId == cajaId && a.UsuarioId == cajeroId))
                contexto.AsignacionesCaja.Add(new AsignacionCaja { CajaId = cajaId, UsuarioId = cajeroId });
        }

        for (var i = 0; i < ClientesDePrueba.Length; i++)
        {
            var datos = ClientesDePrueba[i];
            var cliente = new Cliente
            {
                Nombres = datos.Nombres,
                Apellidos = datos.Apellidos,
                Identificacion = $"000000000{i + 1}",
                Correo = $"cliente{i + 1}@ejemplo.com",
                Telefono = $"099000000{i + 1}",
                Direccion = $"Calle de ejemplo {i + 1} y avenida principal",
                ReferenciaDireccion = "Casa de dos pisos frente al parque",
            };
            contexto.Clientes.Add(cliente);

            if (datos.ServicioId == 0) continue;

            var contrato = new Contrato
            {
                Cliente = cliente,
                ServicioId = datos.ServicioId,
                FormaPagoId = datos.FormaPagoId,
                FechaInicio = ahora.AddMonths(-datos.MesesPagados),
                FechaFin = ahora.AddMonths(12 - datos.MesesPagados),
                CreadoPorUsuario = cajeros[i % 2],
            };
            contexto.Contratos.Add(contrato);

            for (var mes = datos.MesesPagados; mes > 0; mes--)
            {
                contexto.Pagos.Add(new Pago
                {
                    Cliente = cliente,
                    Contrato = contrato,
                    Periodo = ahora.AddMonths(-mes).ToString("yyyy-MM"),
                    Monto = precios[datos.ServicioId],
                    FormaPagoId = datos.FormaPagoId,
                    FechaPago = ahora.AddMonths(-mes),
                    RegistradoPorUsuario = cajeros[i % 2],
                });
            }

            // Un turno ya atendido por cliente, en los días anteriores.
            var emision = ahora.AddDays(-i - 1);
            contexto.Turnos.Add(new Turno
            {
                Codigo = "PS0001",
                TipoAtencionId = 2,
                CajaId = i % 2 + 1,
                Cliente = cliente,
                AtendidoPorUsuario = cajeros[i % 2],
                AsignadoPorUsuario = gestor,
                Fecha = DateOnly.FromDateTime(emision),
                FechaHoraEmision = emision,
                FechaHoraAtencion = emision.AddMinutes(8),
                Estado = "ATE",
            });
        }

        await contexto.SaveChangesAsync();
    }
}
