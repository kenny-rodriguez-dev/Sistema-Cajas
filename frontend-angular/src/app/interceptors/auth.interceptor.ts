import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { SesionService } from '../services/sesion.service';

// Agrega el token a cada petición.
export const authInterceptor: HttpInterceptorFn = (peticion, siguiente) => {
    const sesion = inject(SesionService);
    const router = inject(Router);

    const token = sesion.token;

    // Las peticiones no se pueden modificar, por eso uso clone().
    const peticionConToken = token
        ? peticion.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
        : peticion;

    return siguiente(peticionConToken).pipe(

        catchError((error) => {
            if (error.status === 401) {
                // Si el token venció, cierro la sesión y voy al login.
                sesion.borrar();
                router.navigate(['/login']);
            }
            // Devuelvo el error para que también lo maneje la pantalla.
            return throwError(() => error);
        })
    );
};