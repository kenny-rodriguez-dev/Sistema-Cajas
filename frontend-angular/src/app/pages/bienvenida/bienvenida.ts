import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { DashboardService } from '../../services/dashboard.service';
import { BienvenidaDto } from '../../models/modelos';

// Primera pantalla después de entrar.
@Component({
  selector: 'app-bienvenida',
  imports: [DatePipe],
  templateUrl: './bienvenida.html',
})
export class Bienvenida {
  private servicio = inject(DashboardService);

  datos = signal<BienvenidaDto | null>(null);
  error = signal<string | null>(null);
  cargando = signal(true);

  constructor() {
    this.servicio.bienvenida().subscribe({
      next: (d) => { this.datos.set(d); this.cargando.set(false); },
      error: () => { this.error.set('No se pudieron cargar tus datos'); this.cargando.set(false); },
    });
  }
}