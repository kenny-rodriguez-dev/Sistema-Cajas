import { leerSesion, borrarSesion } from './sesion';

// Hace las peticiones a la API y agrega el token.
export async function apiFetch(
    ruta: string,
    opciones: RequestInit = {}
): Promise<Response> {
    const sesion = leerSesion();

    const cabeceras = new Headers(opciones.headers);

    const esFormData = opciones.body instanceof FormData;

    // Con FormData el navegador pone el Content-Type solo, por eso no lo agrego.
    if (!esFormData) {
        cabeceras.set('Content-Type', 'application/json');
    }

    if (sesion) {
        cabeceras.set('Authorization', `Bearer ${sesion.token}`);
    }

    const respuesta = await fetch(
        `${process.env.NEXT_PUBLIC_API_URL}${ruta}`,
        { ...opciones, headers: cabeceras }
    );

    if (respuesta.status === 401 && typeof window !== 'undefined') {
        borrarSesion();
        window.location.href = '/login';
    }

    return respuesta;
}
