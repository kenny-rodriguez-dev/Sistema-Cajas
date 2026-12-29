import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors,
} from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { DashboardService } from '../../services/dashboard.service';
import { DashboardDto } from '../../models/modelos';

// Revisa que la fecha inicial no sea mayor que la final.
function rangoValido(grupo: AbstractControl): ValidationErrors | null {
  const desde = grupo.get('desde')?.value;
  const hasta = grupo.get('hasta')?.value;

  if (!desde || !hasta) return null;

  // Se comparan como texto porque el formato AAAA-MM-DD mantiene el orden.
  return desde > hasta ? { rangoInvalido: true } : null;
}

// Fecha de hoy con formato AAAA-MM-DD.
function hoy(): string {
  return new Date().toISOString().slice(0, 10);
}

// Números generales del sistema, para el administrador.
@Component({
  selector: 'app-dashboard',
  imports: [ReactiveFormsModule],
  templateUrl: './dashboard.html',
})
export class Dashboard {
  private fb = inject(FormBuilder);
  private servicio = inject(DashboardService);

  datos = signal<DashboardDto | null>(null);
  error = signal<string | null>(null);
  cargando = signal(false);

  filtro = this.fb.nonNullable.group(
    { desde: [hoy()], hasta: [hoy()] },
    { validators: rangoValido }
  );

  constructor() {
    // Carga una vez al abrir. Después, solo con el botón.
    this.cargar();
  }

  cargar(): void {
    if (this.filtro.invalid) {
      // Si el rango está mal, no se consulta.
      this.error.set('La fecha inicial no puede ser mayor que la final');
      return;
    }

    this.cargando.set(true);
    this.error.set(null);

    const { desde, hasta } = this.filtro.getRawValue();

    this.servicio.indicadores(desde, hasta).subscribe({
      next: (d) => { this.datos.set(d); this.cargando.set(false); },
      error: (e: HttpErrorResponse) => {
        this.cargando.set(false);
        // El backend también valida el rango.
        this.error.set(
          e.status === 403
            ? 'Solo los administradores pueden ver el dashboard'
            : (e.error?.mensaje ?? 'No se pudieron cargar los indicadores')
        );
      },
    });
  }
}