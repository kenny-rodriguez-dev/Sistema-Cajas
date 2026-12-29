'use client';

import { useEffect, useState } from 'react';
import { apiFetch } from '@/lib/api';

// La fecha llega como texto.
type Bienvenida = {
    username: string;
    rol: string;
    correo: string;
    miembroDesde: string;
    turnosAtendidosHoy: number;
    descripcionTurnos: string;
    usuariosPendientesAprobacion: number | null;
};

// Tarjeta con un número y su explicación.
function Tarjeta({
    etiqueta,
    valor,
    detalle,
}: {
    etiqueta: string;
    valor: string | number;
    detalle?: string;
}) {
    return (
        <div className="bg-white p-5 rounded-lg border">
            <p className="text-sm text-gray-500">{etiqueta}</p>
            <p className="text-3xl font-bold mt-1">{valor}</p>
            {detalle && <p className="text-xs text-gray-400 mt-2">{detalle}</p>}
        </div>
    );
}

// Primera pantalla después de entrar.
export default function BienvenidaPage() {
    const [datos, setDatos] = useState<Bienvenida | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [cargando, setCargando] = useState(true);

    // Los datos vienen del backend y no de localStorage, porque eso se puede editar.
    useEffect(() => {
        apiFetch('/api/dashboard/bienvenida')
            .then(async (respuesta) => {
                if (!respuesta.ok) throw new Error(`El servidor respondió ${respuesta.status}`);
                setDatos(await respuesta.json());
            })
            .catch((e) => setError(e.message))
            .finally(() => setCargando(false));
    }, []);

    if (cargando) return <main className="p-8 text-gray-500">Cargando...</main>;

    if (error || !datos) {
        return (
            <main className="p-8">
                <div className="p-3 rounded bg-red-100 text-red-800">
                    No se pudieron cargar tus datos. {error}
                </div>
            </main>
        );
    }

    return (
        <main className="p-8">
            <h1 className="text-2xl font-bold mb-1">Bienvenido, {datos.username}</h1>
            <p className="text-gray-600 mb-8">
                {datos.rol} · {datos.correo} · Miembro desde{' '}
                {new Date(datos.miembroDesde).toLocaleDateString('es-EC')}
            </p>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4 max-w-4xl">
                {/* La descripción viene del backend según el rol. */}
                <Tarjeta
                    etiqueta="Turnos atendidos hoy"
                    valor={datos.turnosAtendidosHoy}
                    detalle={datos.descripcionTurnos}
                />

                {/* Comparo con null para que también se muestre cuando el valor es 0. */}
                {datos.usuariosPendientesAprobacion !== null && (
                    <Tarjeta
                        etiqueta="Usuarios pendientes"
                        valor={datos.usuariosPendientesAprobacion}
                        detalle="Esperan aprobación de un administrador"
                    />
                )}
            </div>
        </main>
    );
}