// Aquí se guarda y se lee la sesión.

export type Sesion = {
    token: string;
    username: string;
    rol: string;
};

const CLAVE = 'sesion';

// Guarda la sesión en el navegador.
export function guardarSesion(sesion: Sesion): void {
    // En el servidor no existe localStorage.
    if (typeof window === 'undefined') return;

    localStorage.setItem(CLAVE, JSON.stringify(sesion));
}

// Lee la sesión guardada.
export function leerSesion(): Sesion | null {
    if (typeof window === 'undefined') return null;

    const texto = localStorage.getItem(CLAVE);
    if (!texto) return null;

    try {
        return JSON.parse(texto) as Sesion;
    } catch {
        // Si lo guardado está dañado, lo tomo como si no hubiera sesión.
        return null;
    }
}

// Borra la sesión al salir.
export function borrarSesion(): void {
    if (typeof window === 'undefined') return;
    localStorage.removeItem(CLAVE);
}
