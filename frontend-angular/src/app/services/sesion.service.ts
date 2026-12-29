import { Injectable, signal } from '@angular/core';
import { Sesion } from '../models/modelos';

// Guarda la sesión en el navegador.
@Injectable({ providedIn: 'root' })
export class SesionService {
    private readonly CLAVE = 'sesion';

    // Sesión actual. Cuando cambia, la pantalla se actualiza sola.
    readonly sesion = signal<Sesion | null>(this.leer());

    private leer(): Sesion | null {
        if (typeof localStorage === 'undefined') return null;
        const texto = localStorage.getItem(this.CLAVE);
        if (!texto) return null;
        try { return JSON.parse(texto) as Sesion; }
        // Si lo guardado está dañado, lo tomo como si no hubiera sesión.
        catch { return null; }
    }

    guardar(sesion: Sesion): void {
        localStorage.setItem(this.CLAVE, JSON.stringify(sesion));
        this.sesion.set(sesion);
    }

    borrar(): void {
        localStorage.removeItem(this.CLAVE);
        this.sesion.set(null);
    }

    get token(): string | null {
        return this.sesion()?.token ?? null;
    }
}