import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { SesionService } from '../services/sesion.service';

// Si no hay sesión manda al login. Los permisos de verdad los revisa el backend.
export const authGuard: CanActivateFn = (ruta, estado) => {
    const sesion = inject(SesionService);
    const router = inject(Router);

    if (sesion.sesion()) return true;

    // Guardo la ruta para volver a ella después del login.
    router.navigate(['/login'], { queryParams: { volver: estado.url } });
    return false;
};

// Recibe los roles permitidos, por ejemplo rolGuard(['Administrador']).
export const rolGuard = (rolesPermitidos: string[]): CanActivateFn => {
    return () => {
        const sesion = inject(SesionService);
        const router = inject(Router);

        const rol = sesion.sesion()?.rol;

        if (rol && rolesPermitidos.includes(rol)) return true;

        router.navigate(['/bienvenida']);
        return false;
    };
};