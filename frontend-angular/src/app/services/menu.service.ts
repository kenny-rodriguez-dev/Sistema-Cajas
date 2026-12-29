import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { OpcionMenu } from '../models/modelos';

// Petición del menú.
@Injectable({ providedIn: 'root' })
export class MenuService {
    private http = inject(HttpClient);

    obtenerMenu() {
        // El backend saca el rol del token.
        return this.http.get<OpcionMenu[]>(`${environment.apiUrl}/api/menu`);
    }
}