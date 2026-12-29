using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Infrastructure.Data;

// Conexión con la base de datos: tablas, relaciones y datos iniciales.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<OpcionMenu> OpcionesMenu => Set<OpcionMenu>();
    public DbSet<OpcionMenuRol> OpcionesMenuRoles => Set<OpcionMenuRol>();
    public DbSet<Caja> Cajas => Set<Caja>();
    public DbSet<AsignacionCaja> AsignacionesCaja => Set<AsignacionCaja>();
    public DbSet<SesionCaja> SesionesCaja => Set<SesionCaja>();
    public DbSet<TipoAtencion> TiposAtencion => Set<TipoAtencion>();
    public DbSet<ContadorTurno> ContadoresTurno => Set<ContadorTurno>();
    public DbSet<Turno> Turnos => Set<Turno>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<Equipo> Equipos => Set<Equipo>();
    public DbSet<FormaPago> FormasPago => Set<FormaPago>();
    public DbSet<Contrato> Contratos => Set<Contrato>();
    public DbSet<TokenRecuperacion> TokensRecuperacion => Set<TokenRecuperacion>();
    public DbSet<Pago> Pagos => Set<Pago>();
    public DbSet<SesionUsuario> SesionesUsuario => Set<SesionUsuario>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        // Cliente
        modelo.Entity<Cliente>(entidad =>
        {
            entidad.Property(c => c.Identificacion).HasMaxLength(13).IsRequired();
            entidad.HasIndex(c => c.Identificacion).IsUnique();
            entidad.Property(c => c.Nombres).HasMaxLength(50).IsRequired();
            entidad.Property(c => c.Apellidos).HasMaxLength(50).IsRequired();
            entidad.Property(c => c.Correo).HasMaxLength(120).IsRequired();
            entidad.Property(c => c.Telefono).HasMaxLength(13).IsRequired();
            entidad.Property(c => c.Direccion).HasMaxLength(100).IsRequired();
            entidad.Property(c => c.ReferenciaDireccion).HasMaxLength(100).IsRequired();
        });

        // Rol
        modelo.Entity<Rol>(entidad =>
        {
            entidad.Property(r => r.Nombre).HasMaxLength(50).IsRequired();
            entidad.HasIndex(r => r.Nombre).IsUnique();
            entidad.HasData(
                new Rol { Id = 1, Nombre = "Administrador" },
                new Rol { Id = 2, Nombre = "Gestor" },
                new Rol { Id = 3, Nombre = "Cajero" }
            );
        });

        // Usuario
        modelo.Entity<Usuario>(entidad =>
        {
            entidad.Property(u => u.Username).HasMaxLength(20).IsRequired();
            entidad.HasIndex(u => u.Username).IsUnique();
            entidad.Property(u => u.PasswordHash).HasMaxLength(100).IsRequired();
            entidad.Property(u => u.Correo).HasMaxLength(120).IsRequired();
            entidad.HasOne(u => u.Rol).WithMany(r => r.Usuarios)
                   .HasForeignKey(u => u.RolId).OnDelete(DeleteBehavior.Restrict);
        });

        // Menú
        modelo.Entity<OpcionMenu>(entidad =>
        {
            entidad.Property(o => o.Etiqueta).HasMaxLength(50).IsRequired();
            entidad.Property(o => o.Ruta).HasMaxLength(100).IsRequired();
            entidad.HasData(
                new OpcionMenu { Id = 1, Etiqueta = "Bienvenida", Ruta = "/bienvenida", Orden = 1, Activo = true },
                new OpcionMenu { Id = 2, Etiqueta = "Dashboard", Ruta = "/dashboard", Orden = 2, Activo = true },
                new OpcionMenu { Id = 3, Etiqueta = "Usuarios", Ruta = "/usuarios", Orden = 3, Activo = true },
                new OpcionMenu { Id = 4, Etiqueta = "Asignación de turnos", Ruta = "/turnos", Orden = 4, Activo = true },
                new OpcionMenu { Id = 5, Etiqueta = "Procesos de caja", Ruta = "/caja", Orden = 5, Activo = true },
                new OpcionMenu { Id = 6, Etiqueta = "Clientes", Ruta = "/clientes", Orden = 6, Activo = true },
                new OpcionMenu { Id = 7, Etiqueta = "Carga masiva", Ruta = "/clientes/carga", Orden = 7, Activo = true },
                new OpcionMenu { Id = 8, Etiqueta = "Asignación de cajas", Ruta = "/cajas", Orden = 8, Activo = true },
                new OpcionMenu { Id = 9, Etiqueta = "Atención al cliente", Ruta = "/atencion", Orden = 9, Activo = true }
            );
        });

        modelo.Entity<OpcionMenuRol>(entidad =>
        {
            entidad.HasKey(x => new { x.OpcionMenuId, x.RolId });
            entidad.HasOne(x => x.OpcionMenu).WithMany(o => o.Roles).HasForeignKey(x => x.OpcionMenuId);
            entidad.HasOne(x => x.Rol).WithMany(r => r.OpcionesMenu).HasForeignKey(x => x.RolId);
            entidad.HasData(
                new { OpcionMenuId = 1, RolId = 1 }, new { OpcionMenuId = 1, RolId = 2 },
                new { OpcionMenuId = 1, RolId = 3 }, new { OpcionMenuId = 2, RolId = 1 },
                new { OpcionMenuId = 3, RolId = 1 }, new { OpcionMenuId = 4, RolId = 2 },
                new { OpcionMenuId = 5, RolId = 3 }, new { OpcionMenuId = 6, RolId = 3 },
                new { OpcionMenuId = 7, RolId = 3 },
                new { OpcionMenuId = 3, RolId = 2 },
                new { OpcionMenuId = 8, RolId = 2 },
                new { OpcionMenuId = 9, RolId = 3 }
            );
        });

        // Caja
        modelo.Entity<Caja>(entidad =>
        {
            entidad.Property(c => c.Nombre).HasMaxLength(50).IsRequired();
            entidad.HasData(
                new Caja { Id = 1, Nombre = "Caja 1", Activo = true },
                new Caja { Id = 2, Nombre = "Caja 2", Activo = true }
            );
        });

        modelo.Entity<AsignacionCaja>(entidad =>
        {
            entidad.HasKey(x => new { x.CajaId, x.UsuarioId });
            entidad.HasOne(x => x.Caja).WithMany(c => c.Asignaciones).HasForeignKey(x => x.CajaId);
            entidad.HasOne(x => x.Usuario).WithMany(u => u.Asignaciones).HasForeignKey(x => x.UsuarioId);
        });

        modelo.Entity<SesionCaja>(entidad =>
        {
            entidad.HasOne(s => s.Caja).WithMany(c => c.Sesiones).HasForeignKey(s => s.CajaId);
            entidad.HasOne(s => s.Usuario).WithMany(u => u.Sesiones).HasForeignKey(s => s.UsuarioId);
            entidad.HasIndex(s => s.CajaId).IsUnique().HasFilter("[FechaCierre] IS NULL");
            entidad.HasIndex(s => s.UsuarioId).IsUnique().HasFilter("[FechaCierre] IS NULL");
        });

        // Tipo de atención
        modelo.Entity<TipoAtencion>(entidad =>
        {
            entidad.Property(t => t.Codigo).HasMaxLength(2).IsRequired().IsFixedLength();

            entidad.HasIndex(t => t.Codigo).IsUnique();
            entidad.Property(t => t.Descripcion).HasMaxLength(100).IsRequired();

            entidad.HasData(
                new TipoAtencion { Id = 1, Codigo = "AC", Descripcion = "Atención al cliente", Activo = true },
                new TipoAtencion { Id = 2, Codigo = "PS", Descripcion = "Pago de servicio", Activo = true }
            );
        });

        // Contador de turnos
        modelo.Entity<ContadorTurno>(entidad =>
        {
            // Un contador por tipo y por día.
            entidad.HasKey(x => new { x.TipoAtencionId, x.Fecha });

            entidad.HasOne(x => x.TipoAtencion).WithMany().HasForeignKey(x => x.TipoAtencionId);
        });

        // Turno
        modelo.Entity<Turno>(entidad =>
        {
            entidad.Property(t => t.Codigo).HasMaxLength(6).IsRequired().IsFixedLength();

            // No puede haber dos turnos con el mismo código el mismo día.
            entidad.HasIndex(t => new { t.Codigo, t.Fecha }).IsUnique();

            entidad.Property(t => t.Estado).HasMaxLength(3).IsRequired().IsFixedLength();

            // Solo acepta estos estados.
            entidad.ToTable(t => t.HasCheckConstraint(
                "CK_Turno_Estado",
                "[Estado] IN ('PEN','ATE','CAN')"
            ));

            entidad.HasOne(t => t.TipoAtencion).WithMany(ta => ta.Turnos)
                   .HasForeignKey(t => t.TipoAtencionId).OnDelete(DeleteBehavior.Restrict);

            entidad.HasOne(t => t.Caja).WithMany(c => c.Turnos)
                   .HasForeignKey(t => t.CajaId).OnDelete(DeleteBehavior.Restrict);

            // Hay tres relaciones con Usuario, por eso las escribo una por una.
            entidad.HasOne(t => t.Cliente).WithMany()
                   .HasForeignKey(t => t.ClienteId).OnDelete(DeleteBehavior.Restrict);

            entidad.HasOne(t => t.AtendidoPorUsuario).WithMany()
                   .HasForeignKey(t => t.AtendidoPorUsuarioId).OnDelete(DeleteBehavior.Restrict);

            entidad.HasOne(t => t.AsignadoPorUsuario).WithMany()
                   .HasForeignKey(t => t.AsignadoPorUsuarioId).OnDelete(DeleteBehavior.Restrict);
        });

        // Servicio
        modelo.Entity<Servicio>(entidad =>
        {
            entidad.Property(s => s.Nombre).HasMaxLength(100).IsRequired();
            entidad.Property(s => s.Descripcion).HasMaxLength(150).IsRequired();

            entidad.Property(s => s.Precio).HasPrecision(10, 2);

            entidad.HasData(
                new Servicio { Id = 1, Nombre = "Internet Básico", Descripcion = "Plan hogar de entrada", VelocidadMbps = 50, Precio = 20.00m, Activo = true },
                new Servicio { Id = 2, Nombre = "Internet Plus", Descripcion = "Plan hogar intermedio", VelocidadMbps = 100, Precio = 30.00m, Activo = true },
                new Servicio { Id = 3, Nombre = "Internet Premium", Descripcion = "Plan hogar de alta velocidad", VelocidadMbps = 200, Precio = 45.00m, Activo = true }
            );
        });

        // Equipo
        modelo.Entity<Equipo>(entidad =>
        {
            entidad.Property(e => e.Nombre).HasMaxLength(50).IsRequired();
            entidad.HasOne(e => e.Servicio).WithMany(s => s.Equipos)
                   .HasForeignKey(e => e.ServicioId).OnDelete(DeleteBehavior.Restrict);

            entidad.HasData(
                new Equipo { Id = 1, Nombre = "Router WiFi 5", ServicioId = 1, Activo = true },
                new Equipo { Id = 2, Nombre = "Router WiFi 6", ServicioId = 2, Activo = true },
                new Equipo { Id = 3, Nombre = "Router WiFi 6", ServicioId = 3, Activo = true },
                new Equipo { Id = 4, Nombre = "Repetidor de señal", ServicioId = 3, Activo = true }
            );
        });

        // Forma de pago
        modelo.Entity<FormaPago>(entidad =>
        {
            entidad.Property(f => f.Descripcion).HasMaxLength(50).IsRequired();
            entidad.HasData(
                new FormaPago { Id = 1, Descripcion = "Efectivo", Activo = true },
                new FormaPago { Id = 2, Descripcion = "Tarjeta de crédito", Activo = true },
                new FormaPago { Id = 3, Descripcion = "Débito bancario", Activo = true }
            );
        });

        // Contrato
        modelo.Entity<Contrato>(entidad =>
        {
            entidad.Property(c => c.Estado).HasMaxLength(3).IsRequired().IsFixedLength();

            entidad.ToTable(t => t.HasCheckConstraint(
                "CK_Contrato_Estado",
                "[Estado] IN ('VIG','SUS','REN','CAN')"
            ));

            // Un cliente solo puede tener un contrato activo. El filtro deja fuera
            // los sustituidos y cancelados.
            entidad.HasIndex(c => c.ClienteId)
                   .IsUnique()
                   .HasFilter("[Estado] IN ('VIG','REN')");

            entidad.HasOne(c => c.Cliente).WithMany()
                   .HasForeignKey(c => c.ClienteId).OnDelete(DeleteBehavior.Restrict);

            entidad.HasOne(c => c.Servicio).WithMany()
                   .HasForeignKey(c => c.ServicioId).OnDelete(DeleteBehavior.Restrict);

            entidad.HasOne(c => c.FormaPago).WithMany()
                   .HasForeignKey(c => c.FormaPagoId).OnDelete(DeleteBehavior.Restrict);

            entidad.HasOne(c => c.CreadoPorUsuario).WithMany()
                   .HasForeignKey(c => c.CreadoPorUsuarioId).OnDelete(DeleteBehavior.Restrict);

            // Apunta a la misma tabla, al contrato anterior.
            entidad.HasOne(c => c.ContratoAnterior).WithMany()
                   .HasForeignKey(c => c.ContratoAnteriorId).OnDelete(DeleteBehavior.Restrict);
        });

        // Token de recuperación
        modelo.Entity<TokenRecuperacion>(entidad =>
        {
            entidad.Property(t => t.TokenHash).HasMaxLength(100).IsRequired();

            // Índice para encontrar el token más rápido.
            entidad.HasIndex(t => t.TokenHash);

            // Si se borra el usuario, se borran sus tokens.
            entidad.HasOne(t => t.Usuario).WithMany()
                   .HasForeignKey(t => t.UsuarioId)
                   .OnDelete(DeleteBehavior.Cascade);
        });

        // Pago
        modelo.Entity<Pago>(entidad =>
        {
            entidad.Property(p => p.Periodo).HasMaxLength(7).IsFixedLength().IsRequired();

            entidad.Property(p => p.Monto).HasPrecision(10, 2);

            // Un solo pago por cliente y por mes, aunque dos cajeros cobren a la vez.
            entidad.HasIndex(p => new { p.ClienteId, p.Periodo }).IsUnique();

            // No se puede borrar nada que tenga pagos.
            entidad.HasOne(p => p.Cliente).WithMany()
                   .HasForeignKey(p => p.ClienteId).OnDelete(DeleteBehavior.Restrict);
            entidad.HasOne(p => p.Contrato).WithMany()
                   .HasForeignKey(p => p.ContratoId).OnDelete(DeleteBehavior.Restrict);
            entidad.HasOne(p => p.FormaPago).WithMany()
                   .HasForeignKey(p => p.FormaPagoId).OnDelete(DeleteBehavior.Restrict);
            entidad.HasOne(p => p.RegistradoPorUsuario).WithMany()
                   .HasForeignKey(p => p.RegistradoPorUsuarioId).OnDelete(DeleteBehavior.Restrict);
        });

        // Sesión de usuario
        modelo.Entity<SesionUsuario>(entidad =>
        {
            entidad.Property(s => s.Jti).HasMaxLength(36).IsFixedLength().IsRequired();

            // Se consulta en cada petición, por eso lleva índice.
            entidad.HasIndex(s => s.Jti).IsUnique();

            entidad.Property(s => s.MotivoCierre).HasMaxLength(30);

            entidad.HasOne(s => s.Usuario).WithMany()
                   .HasForeignKey(s => s.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        });
    }
    protected override void ConfigureConventions(ModelConfigurationBuilder configuracion)
    {
        // Todas las fechas se guardan y se leen en UTC.
        configuracion.Properties<DateTime>().HaveConversion<ConvertidorFechaUtc>();
        configuracion.Properties<DateTime?>().HaveConversion<ConvertidorFechaUtcNullable>();
    }
}

public class ConvertidorFechaUtc : ValueConverter<DateTime, DateTime>
{
    public ConvertidorFechaUtc() : base(
        fecha => fecha.ToUniversalTime(),

        // SQL Server no guarda si la fecha es UTC, por eso la marco al leerla.
        fecha => DateTime.SpecifyKind(fecha, DateTimeKind.Utc)
    )
    { }
}

// Lo mismo para las fechas que pueden ser null.
public class ConvertidorFechaUtcNullable : ValueConverter<DateTime?, DateTime?>
{
    public ConvertidorFechaUtcNullable() : base(
        fecha => fecha.HasValue ? fecha.Value.ToUniversalTime() : fecha,
        fecha => fecha.HasValue ? DateTime.SpecifyKind(fecha.Value, DateTimeKind.Utc) : fecha
    )
    { }
}