'use client';

import { useEffect, useState } from 'react';
import { useRouter, usePathname } from 'next/navigation';
import Link from 'next/link';
import { apiFetch } from '@/lib/api';
import { leerSesion, borrarSesion } from '@/lib/sesion';

type OpcionMenu = {
    etiqueta: string;
    ruta: string;
};

// Menú lateral y contenido de las pantallas privadas.
export default function LayoutPrivado({
    children,
}: {
    children: React.ReactNode;
}) {
    const router = useRouter();
    // Para marcar la opción activa del menú.
    const pathname = usePathname();

    const [cargando, setCargando] = useState(true);
    const [menu, setMenu] = useState<OpcionMenu[]>([]);
    const [usuario, setUsuario] = useState('');
    const [rol, setRol] = useState('');

    useEffect(() => {
        const sesion = leerSesion();

        // Si no hay sesión manda al login. Protege todas las pantallas de esta carpeta.
        if (!sesion) {
            router.replace('/login');
            return;
        }

        setUsuario(sesion.username);
        setRol(sesion.rol);

        apiFetch('/api/menu')
            .then((respuesta) => {
                if (!respuesta.ok) throw new Error('No se pudo cargar el menú');
                return respuesta.json();
            })
            .then((opciones: OpcionMenu[]) => setMenu(opciones))
            // Si falla, el menú queda vacío.
            .catch(() => setMenu([]))
            .finally(() => setCargando(false));
    }, [router]);

    // Primero aviso al backend y después borro el token, porque la petición
    // lo necesita.
    async function cerrarSesion() {
        try {
            await apiFetch('/api/auth/logout', { method: 'POST' });
        } catch {
            // Si no hay conexión, igual cierro la sesión en el navegador.
        }
        borrarSesion();
        router.replace('/login');
    }

    if (cargando) {
        // Mientras carga el menú.
        return (
            <div className="min-h-screen flex items-center justify-center text-gray-500">
                Cargando...
            </div>
        );
    }

    return (
        <div className="min-h-screen flex">

            {/* Menú lateral */}
            <aside className="w-64 bg-slate-800 text-slate-100 flex flex-col">
                <div className="p-5 border-b border-slate-700">
                    <h2 className="font-bold text-lg">Gestión de Caja</h2>
                    <p className="text-sm text-slate-400 mt-1">{usuario}</p>
                    <span className="inline-block mt-2 text-xs bg-slate-700 px-2 py-1 rounded">
                        {rol}
                    </span>
                </div>

                <nav className="flex-1 p-3">
                    {menu.map((opcion) => {
                        const activa = pathname === opcion.ruta;

                        // El backend ya manda solo las opciones del rol.
                        return (
                            <Link
                                key={opcion.ruta}
                                href={opcion.ruta}
                                className={`block px-3 py-2 rounded mb-1 text-sm ${activa
                                    ? 'bg-blue-600 text-white'
                                    : 'text-slate-300 hover:bg-slate-700'
                                    }`}
                            >
                                {opcion.etiqueta}
                            </Link>
                        );
                    })}

                    {menu.length === 0 && (
                        <p className="text-slate-500 text-sm px-3">Sin opciones</p>
                    )}
                </nav>

                <div className="p-3 border-t border-slate-700">
                    <button
                        onClick={cerrarSesion}
                        className="w-full text-left px-3 py-2 rounded text-sm
                       text-slate-300 hover:bg-slate-700"
                    >
                        Cerrar sesión
                    </button>
                </div>
            </aside>

            {/* Contenido */}
            <div className="flex-1 bg-gray-50">
                {children}
            </div>
        </div>
    );
}