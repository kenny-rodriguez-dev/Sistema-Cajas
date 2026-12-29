import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { PagoDto } from '../models/modelos';

// Peticiones de pagos.
@Injectable({ providedIn: 'root' })
export class PagosService {
    private http = inject(HttpClient);
    private url = `${environment.apiUrl}/api/pagos`;

    registrar(contratoId: number, periodo: string) {
        // El monto lo pone el servidor.
        return this.http.post<{ mensaje: string }>(this.url, { contratoId, periodo });
    }

    historial(clienteId: number) {
        return this.http.get<PagoDto[]>(`${this.url}/cliente/${clienteId}`);
    }
}