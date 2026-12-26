/*
   Gestión de Caja - Stored procedures (SQL Server)

   Se crean solos con las migraciones de Entity Framework.
   Este archivo es solo para consultarlos.
*/

USE GestionCaja;
GO

/*
   1. sp_SiguienteNumeroTurno

   Devuelve el siguiente número de turno según el tipo de atención y la fecha.
   Lee y suma en una sola sentencia, para que no se repita el número si se
   piden dos turnos al mismo tiempo.
*/

CREATE OR ALTER PROCEDURE sp_SiguienteNumeroTurno
    @TipoAtencionId INT,
    @Fecha          DATE,
    @Numero         INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION;

    UPDATE ContadoresTurno WITH (UPDLOCK, SERIALIZABLE)
    SET @Numero = UltimoNumero = UltimoNumero + 1
    WHERE TipoAtencionId = @TipoAtencionId
      AND Fecha = @Fecha;

    -- Primer turno del día para este tipo.
    IF @@ROWCOUNT = 0
    BEGIN
        INSERT INTO ContadoresTurno (TipoAtencionId, Fecha, UltimoNumero)
        VALUES (@TipoAtencionId, @Fecha, 1);
        SET @Numero = 1;
    END

    COMMIT TRANSACTION;
END
GO

/* Ejemplo de uso:

   DECLARE @n INT;
   EXEC sp_SiguienteNumeroTurno
        @TipoAtencionId = 1,
        @Fecha          = '2026-09-24',
        @Numero         = @n OUTPUT;
   SELECT @n AS NumeroEntregado;
*/

/*
   2. sp_IndicadoresDashboard

   Devuelve tres resultados: usuarios, cajas y totales del periodo.
   Uso SYSUTCDATETIME() porque las fechas se guardan en UTC.
   ConSesionActiva cuenta usuarios conectados y OperandoCaja, usuarios con una
   caja abierta.
*/

CREATE OR ALTER PROCEDURE sp_IndicadoresDashboard
    @Desde DATETIME2,
    @Hasta DATETIME2
AS
BEGIN
    SET NOCOUNT ON;

    -- Usuarios
    SELECT
        COUNT(*)                                                             AS Total,
        SUM(CASE WHEN u.Activo = 1 THEN 1 ELSE 0 END)                       AS Activos,
        SUM(CASE WHEN u.Activo = 0 THEN 1 ELSE 0 END)                       AS Inactivos,
        SUM(CASE WHEN u.Aprobado = 0 THEN 1 ELSE 0 END)                     AS PendientesAprobacion,
        SUM(CASE WHEN u.BloqueadoHasta > SYSUTCDATETIME() THEN 1 ELSE 0 END) AS Bloqueados,
        SUM(CASE WHEN r.Nombre = 'Gestor' THEN 1 ELSE 0 END)                AS Gestores,
        SUM(CASE WHEN r.Nombre = 'Cajero' THEN 1 ELSE 0 END)                AS Cajeros,
        (SELECT COUNT(DISTINCT s.UsuarioId) FROM SesionesUsuario s
          WHERE s.FechaCierre IS NULL
            AND s.FechaExpiracion > SYSUTCDATETIME())                       AS ConSesionActiva,
        (SELECT COUNT(*) FROM SesionesCaja WHERE FechaCierre IS NULL)       AS OperandoCaja
    FROM Usuarios u
    INNER JOIN Roles r ON r.Id = u.RolId;

    -- Cajas
    SELECT
        c.Nombre AS Caja,
        (SELECT COUNT(*) FROM AsignacionesCaja WHERE CajaId = c.Id)         AS CajerosAsignados,
        (SELECT COUNT(*) FROM Turnos
          WHERE CajaId = c.Id AND Estado = 'ATE'
            AND FechaHoraEmision BETWEEN @Desde AND @Hasta)                 AS TurnosAtendidos,
        (SELECT TOP 1 u.Username
           FROM SesionesCaja s
           INNER JOIN Usuarios u ON u.Id = s.UsuarioId
          WHERE s.CajaId = c.Id AND s.FechaCierre IS NULL)                  AS OcupadaPor
    FROM Cajas c
    WHERE c.Activo = 1
    ORDER BY c.Nombre;

    -- Totales del periodo
    SELECT
        (SELECT COUNT(*) FROM Turnos
          WHERE FechaHoraEmision BETWEEN @Desde AND @Hasta)                 AS TurnosEmitidos,
        (SELECT COUNT(*) FROM Turnos
          WHERE Estado = 'ATE' AND FechaHoraEmision BETWEEN @Desde AND @Hasta) AS TurnosAtendidos,
        (SELECT COUNT(*) FROM Turnos
          WHERE Estado = 'PEN' AND FechaHoraEmision BETWEEN @Desde AND @Hasta) AS TurnosPendientes,
        (SELECT COUNT(*) FROM Contratos
          WHERE Estado IN ('VIG', 'REN'))                                   AS ContratosActivos;
END
GO

/* Ejemplo de uso:

   EXEC sp_IndicadoresDashboard
        @Desde = '2026-09-01T00:00:00',
        @Hasta = '2026-09-30T23:59:59.9999999';
*/
