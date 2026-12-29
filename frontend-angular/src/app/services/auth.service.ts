import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, of, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { RespuestaLogin } from '../models/modelos';
import { SesionService } from './sesion.service';

// Peticiones para entrar, salir y recuperar la contraseña.
@Injectable({ providedIn: 'root' })
export class AuthService {
    private http = inject(HttpClient);
    private sesionService = inject(SesionService);

    login(username: string, password: string) {
        return this.http
            .post<RespuestaLogin>(`${environment.apiUrl}/api/auth/login`, { username, password })
            .pipe(
                tap((respuesta) => {
                    this.sesionService.guardar({
                        token: respuesta.token,
                        username: respuesta.username,
                        rol: respuesta.rol,
                    });
                })
            );
    }

    recuperar(correo: string) {
        return this.http.post<{ mensaje: string }>(
            `${environment.apiUrl}/api/auth/recuperar`, { correo }
        );
    }

    restablecer(token: string, nuevaPassword: string) {
        return this.http.post<{ mensaje: string }>(
            `${environment.apiUrl}/api/auth/restablecer`, { token, nuevaPassword }
        );
    }

    // Hay que llamarlo con subscribe(). Si no, no hace nada.
    logout() {
        return this.http.post(`${environment.apiUrl}/api/auth/logout`, {}).pipe(
            // Si el backend no responde, igual cierro la sesión en el navegador.
            catchError(() => of(null)),

            // Se borra al final porque la petición todavía necesita el token.
            tap(() => this.sesionService.borrar())
        );
    }
}