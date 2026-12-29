'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import { guardarSesion } from '@/lib/sesion';
import Link from 'next/link';

// Usuarios de prueba. Son públicos, están en el README.
const CUENTAS = [
    { rol: 'Administrador', username: 'admin0001', password: 'Admin1234' },
    { rol: 'Gestor', username: 'gestor0001', password: 'Gestor1234' },
    { rol: 'Cajero', username: 'cajero0001', password: 'Cajero1234' },
];

// Pantalla para entrar.
export default function LoginPage() {
    const router = useRouter();

    const [username, setUsername] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState<string | null>(null);
    const [enviando, setEnviando] = useState(false);
    const [demora, setDemora] = useState(false);

    function manejarEnvio(evento: React.FormEvent) {
        evento.preventDefault();
        entrar(username, password);
    }

    async function entrar(username: string, password: string) {
        // Reviso los campos antes de enviar.
        if (!username.trim() || !password.trim()) {
            setError('Ingresa tu usuario y tu contraseña');
            return;
        }

        setEnviando(true);
        setError(null);

        // El servidor gratuito se apaga cuando nadie lo usa. Si demora, aviso que está encendiendo.
        const aviso = setTimeout(() => setDemora(true), 4000);

        try {
            // Aquí uso fetch normal porque todavía no hay token.
            const respuesta = await fetch(
                `${process.env.NEXT_PUBLIC_API_URL}/api/auth/login`,
                {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ username, password }),
                }
            );

            if (respuesta.status === 401 || respuesta.status === 423) {
                // 423: cuenta bloqueada. El mensaje viene del backend.
                const problema = await respuesta.json();
                setError(problema.mensaje);
                return;
            }

            if (!respuesta.ok) {
                setError('No se pudo iniciar sesión. Intenta de nuevo.');
                return;
            }

            const datos = await respuesta.json();

            guardarSesion({
                token: datos.token,
                username: datos.username,
                rol: datos.rol,
            });

            router.push('/bienvenida');

        } catch {
            setError('No se pudo conectar con el servidor');
        } finally {
            clearTimeout(aviso);
            setDemora(false);
            setEnviando(false);
        }
    }

    return (
        <main className="min-h-screen flex items-center justify-center bg-gray-50">
            <div className="w-full max-w-sm bg-white p-8 rounded-lg shadow">
                <h1 className="text-2xl font-bold mb-6 text-center">Iniciar sesión</h1>

                {error && (
                    <div className="mb-4 p-3 rounded bg-red-100 text-red-800 text-sm">
                        {error}
                    </div>
                )}

                <form onSubmit={manejarEnvio}>
                    <div className="mb-4">
                        <label className="block text-sm font-medium mb-1">Usuario</label>
                        <input
                            className="w-full border border-gray-300 rounded px-3 py-2"
                            value={username}
                            onChange={(e) => setUsername(e.target.value)}
                            autoComplete="username"
                        />
                    </div>

                    <div className="mb-6">
                        <label className="block text-sm font-medium mb-1">Contraseña</label>
                        <input
                            type="password"
                            className="w-full border border-gray-300 rounded px-3 py-2"
                            value={password}
                            onChange={(e) => setPassword(e.target.value)}
                            autoComplete="current-password"
                        />
                    </div>

                    <button
                        type="submit"
                        disabled={enviando}
                        className="w-full bg-blue-600 text-white rounded py-2 font-medium
                       disabled:bg-gray-400 disabled:cursor-not-allowed"
                    >
                        {enviando ? 'Entrando...' : 'Entrar'}
                    </button>
                    <Link href="/recuperar" className="block mt-4 text-center text-sm text-blue-600 underline">
                        ¿Olvidaste tu contraseña?
                    </Link>
                </form>

                {demora && (
                    <p role="status" className="mt-4 text-sm text-gray-600 text-center">
                        El servidor se está encendiendo. Puede tardar un par de minutos.
                    </p>
                )}

                <div className="mt-6 border-t border-gray-200 pt-4">
                    <p className="mb-2 text-sm text-gray-600 text-center">Entrar con una cuenta de prueba</p>
                    <div className="grid grid-cols-3 gap-2">
                        {CUENTAS.map((c) => (
                            <button
                                key={c.rol}
                                type="button"
                                disabled={enviando}
                                onClick={() => entrar(c.username, c.password)}
                                className="border border-gray-300 rounded py-2 text-xs font-medium hover:bg-gray-50 disabled:text-gray-400"
                            >
                                {c.rol}
                            </button>
                        ))}
                    </div>
                </div>
            </div>
        </main>
    );
}
