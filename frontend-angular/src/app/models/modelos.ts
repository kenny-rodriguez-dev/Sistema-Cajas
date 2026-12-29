// Datos que envía y recibe la API.

export interface RespuestaLogin {
    token: string;
    username: string;
    rol: string;
    expira: string;
}

// Sesión que se guarda en el navegador.
export interface Sesion {
    token: string;
    username: string;
    rol: string;
}

// Opción del menú.
export interface OpcionMenu {
    etiqueta: string;
    ruta: string;
}

// Datos de la pantalla de bienvenida.
export interface BienvenidaDto {
    username: string;
    rol: string;
    correo: string;
    miembroDesde: string;
    turnosAtendidosHoy: number;
    descripcionTurnos: string;
    usuariosPendientesAprobacion: number | null;
}
// Clientes
export interface CrearClienteDto {
    nombres: string;
    apellidos: string;
    identificacion: string;
    correo: string;
    telefono: string;
    direccion: string;
    referenciaDireccion: string;
}

// Carga masiva
export interface ErrorFila {
    fila: number;  // como se ve en Excel
    errores: string[];
}

export interface ResultadoCarga {
    exitoso: boolean;
    filasLeidas: number;
    filasImportadas: number;
    errores: ErrorFila[];
    mensaje: string;
}

// Usuarios
export interface UsuarioLista {
    id: number;
    username: string;
    correo: string;
    rol: string;
    rolId: number;
    activo: boolean;
    aprobado: boolean;
    fechaCreacion: string;
    creadoPor: string | null;
    bloqueadoHasta: string | null;
    sesionesActivas: number;
}

export interface CrearUsuarioDto {
    username: string;
    password: string;
    correo: string;
    rolId: number;
}

// Dashboard
export interface IndicadoresUsuarios {
    total: number;
    activos: number;
    inactivos: number;
    pendientesAprobacion: number;
    conSesionActiva: number;
    sinSesionActiva: number;
    operandoCaja: number;
    gestores: number;
    cajeros: number;
    bloqueados: number;
}

export interface IndicadorCaja {
    caja: string;
    cajerosAsignados: number;
    turnosAtendidos: number;
    ocupadaPor: string | null;
}

export interface DashboardDto {
    usuarios: IndicadoresUsuarios;
    cajas: IndicadorCaja[];
    turnosEmitidos: number;
    turnosAtendidos: number;
    turnosPendientes: number;
    contratosActivos: number;
}

// Turnos y cajas
export interface CajaLista {
    id: number;
    nombre: string;
}

export interface CajeroAsignado {
    id: number;
    username: string;
}

export interface CajaDetalle extends CajaLista {
    cajerosAsignados: CajeroAsignado[];
    ocupadaPor: string | null;
}

export interface TipoAtencion {
    id: number;
    codigo: string;  // AC, PS
    descripcion: string;
}

// Turno del día.
export interface Turno {
    id: number;
    codigo: string;  // AC0001
    tipoAtencion: string;
    caja: string;
    estado: string;  // PEN, ATE o CAN
    fechaHoraEmision: string;
    atendidoPor: string | null;
}

export interface MiCaja {
    id: number;
    nombre: string;
    ocupadaPor: string | null;
    esMia: boolean;
}

export interface MisCajasRespuesta {
    miSesionCajaId: number | null;  // null si no tengo ninguna abierta
    cajas: MiCaja[];
}

export interface Cliente extends CrearClienteDto {
    id: number;
    activo: boolean;
}

// Igual que CrearClienteDto, pero sin la identificación.
export type ActualizarClienteDto = Omit<CrearClienteDto, 'identificacion'>;

// Atención al cliente
export interface ServicioDto {
    id: number;
    nombre: string;
    descripcion: string;
    velocidadMbps: number;
    precio: number;
    equipos: string[];
}

export interface FormaPagoDto {
    id: number;
    descripcion: string;
}

export interface ContratoDto {
    id: number;
    servicio: string;
    velocidadMbps: number;
    precio: number;
    formaPago: string;
    estado: string;
    fechaInicio: string;
    fechaFin: string;
    contratoAnteriorId: number | null;
}

export interface PagoDto {
    id: number;
    periodo: string;
    monto: number;
    formaPago: string;
    servicio: string;
    fechaPago: string;
    registradoPor: string;
}

export interface ActualizarUsuarioDto {
    correo: string;
    rolId: number;
    activo: boolean;
}