import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { CajaDetalle, MisCajasRespuesta, TipoAtencion, Turno } from '../models/modelos';

type Mensaje = { mensaje: string };

// Peticiones de turnos y de cajas.
@Injectable({ providedIn: 'root' })
export class TurnosService {
    private http = inject(HttpClient);
    private api = environment.apiUrl;

    // Turnos
    listarTipos() {
        return this.http.get<TipoAtencion[]>(`${this.api}/api/turnos/tipos`);
    }

    listarDelDia() {
        return this.http.get<Turno[]>(`${this.api}/api/turnos`);
    }

    crear(cajaId: number, tipoAtencionId: number) {
        return this.http.post<{ id: number; codigo: string; mensaje: string }>(
            `${this.api}/api/turnos`, { cajaId, tipoAtencionId }
        );
    }

    atender(turnoId: number) {
        return this.http.post<Mensaje>(`${this.api}/api/turnos/${turnoId}/atender`, {});
    }

    cancelarTurno(turnoId: number) {
        return this.http.post<Mensaje>(`${this.api}/api/turnos/${turnoId}/cancelar`, {});
    }

    // Cajas
    listarCajas() {
        return this.http.get<CajaDetalle[]>(`${this.api}/api/cajas`);
    }

    asignarCajero(cajaId: number, usuarioId: number) {
        return this.http.post<Mensaje>(`${this.api}/api/cajas/${cajaId}/asignaciones`, { usuarioId });
    }

    quitarCajero(cajaId: number, usuarioId: number) {
        return this.http.delete<Mensaje>(`${this.api}/api/cajas/${cajaId}/asignaciones/${usuarioId}`);
    }

    misCajas() {
        // Solo las cajas asignadas al cajero.
        return this.http.get<MisCajasRespuesta>(`${this.api}/api/cajas/mis-cajas`);
    }

    abrirCaja(cajaId: number) {
        return this.http.post<Mensaje>(`${this.api}/api/cajas/${cajaId}/abrir`, {});
    }

    cerrarCaja() {
        return this.http.post<Mensaje>(`${this.api}/api/cajas/cerrar`, {});
    }
}