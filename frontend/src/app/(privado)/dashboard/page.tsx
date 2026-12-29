'use client';

import { useState, useCallback, useEffect } from 'react';
import { apiFetch } from '@/lib/api';

type IndicadoresUsuarios = {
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
};

type IndicadorCaja = {
    caja: string;
    cajerosAsignados: number;
    turnosAtendidos: number;
    ocupadaPor: string | null;
};

type Dashboard = {
    usuarios: IndicadoresUsuarios;
    cajas: IndicadorCaja[];
    turnosEmitidos: number;
    turnosAtendidos: number;
    turnosPendientes: number;
    contratosActivos: number;
};

function hoyTexto(): string {
    // Fecha con formato AAAA-MM-DD.
    return new Date().toISOString().slice(0, 10);
}

// Cuadro con un número.
function Indicador({
    etiqueta,
    valor,
    color = 'text-gray-900',
}: {
    etiqueta: string;
    valor: number;
    color?: string;
}) {
    return (
        <div className="bg-white p-4 rounded-lg border">
            <p className="text-xs text-gray-500 uppercase tracking-wide">{etiqueta}</p>
            <p className={`text-2xl font-bold mt-1 ${color}`}>{valor}</p>
        </div>
    );
}

// Números generales del sistema, para el administrador.
export default function DashboardPage() {
    const [desde, setDesde] = useState(hoyTexto());
    const [hasta, setHasta] = useState(hoyTexto());
    const [datos, setDatos] = useState<Dashboard | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [cargando, setCargando] = useState(false);

    const cargar = useCallback(async () => {
        setCargando(true);
        setError(null);

        // Revisa el formato AAAA-MM-DD.
        const formatoValido = /^\d{4}-\d{2}-\d{2}$/;

        if (!formatoValido.test(desde) || !formatoValido.test(hasta)) {
            setError('Selecciona fechas válidas');
            setCargando(false);
            return;
        }

        // Se comparan como texto porque ese formato mantiene el orden.
        if (desde > hasta) {
            setError('La fecha inicial no puede ser mayor que la final');
            setCargando(false);
            return;
        }

        try {
            const respuesta = await apiFetch(
                `/api/dashboard?desde=${desde}&hasta=${hasta}`
            );

            // Reviso el estado antes de leer el cuerpo.
            if (respuesta.status === 403) {
                setError('Solo los administradores pueden ver el dashboard');
                return;
            }

            if (!respuesta.ok) {
                setError(`El servidor respondió ${respuesta.status}`);
                return;
            }

            setDatos(await respuesta.json());
        } catch {
            setError('No se pudo conectar con el servidor');
        } finally {
            setCargando(false);
        }
    }, [desde, hasta]);

    // Solo carga al abrir. Después se consulta con el botón.
    useEffect(() => {
        cargar();
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);

    return (
        <main className="p-8">
            <h1 className="text-2xl font-bold mb-6">Dashboard</h1>

            {/* Filtro de fechas */}
            <div className="bg-white border rounded-lg p-4 mb-6 flex flex-wrap gap-4 items-end">
                <div>
                    <label className="block text-xs text-gray-500 mb-1">Desde</label>
                    <input
                        type="date"
                        value={desde}
                        onChange={(e) => setDesde(e.target.value)}
                        className="border rounded px-3 py-2 text-sm"
                    />
                </div>
                <div>
                    <label className="block text-xs text-gray-500 mb-1">Hasta</label>
                    <input
                        type="date"
                        value={hasta}
                        onChange={(e) => setHasta(e.target.value)}
                        className="border rounded px-3 py-2 text-sm"
                    />
                </div>
                <button
                    onClick={cargar}
                    disabled={cargando}
                    className="bg-blue-600 text-white rounded px-5 py-2 text-sm font-medium
                     disabled:bg-gray-400"
                >
                    {cargando ? 'Cargando...' : 'Actualizar'}
                </button>
            </div>

            {error && (
                <div className="mb-6 p-3 rounded bg-red-100 text-red-800">{error}</div>
            )}

            {datos && (
                <>
                    {/* Usuarios */}
                    <h2 className="text-lg font-semibold mb-3">Usuarios</h2>
                    <div className="grid grid-cols-2 md:grid-cols-4 gap-3 mb-8">
                        <Indicador etiqueta="Total" valor={datos.usuarios.total} />
                        <Indicador etiqueta="Activos" valor={datos.usuarios.activos} color="text-green-600" />
                        <Indicador etiqueta="Inactivos" valor={datos.usuarios.inactivos} color="text-gray-400" />
                        <Indicador etiqueta="Sin aprobar" valor={datos.usuarios.pendientesAprobacion} color="text-amber-600" />
                        <Indicador etiqueta="Bloqueados" valor={datos.usuarios.bloqueados} color="text-red-600" />
                        <Indicador etiqueta="Gestores" valor={datos.usuarios.gestores} />
                        <Indicador etiqueta="Cajeros" valor={datos.usuarios.cajeros} />
                        <Indicador etiqueta="Con sesión activa" valor={datos.usuarios.conSesionActiva} color="text-green-600" />
                        <Indicador etiqueta="Sin sesión" valor={datos.usuarios.sinSesionActiva} color="text-gray-400" />
                        <Indicador etiqueta="Operando una caja" valor={datos.usuarios.operandoCaja} color="text-blue-600" />
                    </div>

                    {/* Periodo */}
                    <h2 className="text-lg font-semibold mb-3">
                        Actividad del periodo
                    </h2>
                    <div className="grid grid-cols-2 md:grid-cols-4 gap-3 mb-8">
                        <Indicador etiqueta="Turnos emitidos" valor={datos.turnosEmitidos} />
                        <Indicador etiqueta="Atendidos" valor={datos.turnosAtendidos} color="text-green-600" />
                        <Indicador etiqueta="Pendientes" valor={datos.turnosPendientes} color="text-amber-600" />
                        <Indicador etiqueta="Contratos activos" valor={datos.contratosActivos} />
                    </div>

                    {/* Cajas */}
                    <h2 className="text-lg font-semibold mb-3">Cajas</h2>
                    {/* Máximo dos cajeros por caja. */}
                    <table className="w-full bg-white border rounded-lg overflow-hidden text-sm">
                        <thead className="bg-gray-100">
                            <tr>
                                <th className="text-left px-4 py-2">Caja</th>
                                <th className="text-left px-4 py-2">Cajeros asignados</th>
                                <th className="text-left px-4 py-2">Turnos atendidos</th>
                                <th className="text-left px-4 py-2">Estado</th>
                            </tr>
                        </thead>
                        <tbody>
                            {datos.cajas.map((c) => (
                                <tr key={c.caja} className="border-t">
                                    <td className="px-4 py-2 font-medium">{c.caja}</td>
                                    <td className="px-4 py-2">{c.cajerosAsignados} / 2</td>
                                    <td className="px-4 py-2">{c.turnosAtendidos}</td>
                                    <td className="px-4 py-2">
                                        {c.ocupadaPor ? (
                                            <span className="text-blue-700">
                                                Operando: {c.ocupadaPor}
                                            </span>
                                        ) : (
                                            <span className="text-gray-400">Libre</span>
                                        )}
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </>
            )}
        </main>
    );
}