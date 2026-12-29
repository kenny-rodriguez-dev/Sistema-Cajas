import { Component, computed, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { Observable, forkJoin } from 'rxjs';
import { TurnosService } from '../../services/turnos.service';
import { MiCaja, Turno } from '../../models/modelos';

// Pantalla del cajero para abrir su caja y atender turnos.
@Component({
  selector: 'app-caja',
  templateUrl: './caja.html',
})
export class Caja {
  private servicio = inject(TurnosService);

  cajas = signal<MiCaja[]>([]);
  miSesionCajaId = signal<number | null>(null);
  turnos = signal<Turno[]>([]);

  error = signal<string | null>(null);
  exito = signal<string | null>(null);
  cargando = signal(true);
  ocupado = signal(false);

  miCaja = computed(() =>
    this.cajas().find((c) => c.id === this.miSesionCajaId()) ?? null
  );

  turnosDeMiCaja = computed(() => {
    const caja = this.miCaja();
    if (!caja) return [];
    // Turnos pendientes de la caja que tengo abierta.
    return this.turnos().filter((t) => t.estado === 'PEN' && t.caja === caja.nombre);
  });

  constructor() {
    this.cargar();
  }

  cargar(): void {
    forkJoin({
      misCajas: this.servicio.misCajas(),
      turnos: this.servicio.listarDelDia(),
    }).subscribe({
      next: (r) => {
        this.cajas.set(r.misCajas.cajas);
        this.miSesionCajaId.set(r.misCajas.miSesionCajaId);
        this.turnos.set(r.turnos);
        this.cargando.set(false);
      },
      error: (e: HttpErrorResponse) => {
        this.cargando.set(false);
        this.error.set(
          e.status === 403 ? 'Esta pantalla es solo para cajeros'
            : 'No se pudieron cargar los datos'
        );
      },
    });
  }

  // Abrir, cerrar y atender hacen lo mismo: un POST y recargar.
  private ejecutar(accion: Observable<{ mensaje: string }>, mensajeExito: string): void {
    this.error.set(null);
    this.exito.set(null);
    this.ocupado.set(true);

    accion.subscribe({
      next: () => {
        this.exito.set(mensajeExito);
        this.ocupado.set(false);
        this.cargar();
      },
      error: (e: HttpErrorResponse) => {
        this.ocupado.set(false);
        this.error.set(
          e.status === 403 ? 'No tienes permiso para esta acción'
            : (e.error?.mensaje ?? 'No se pudo completar la acción')
        );
      },
    });
  }

  abrir(cajaId: number): void {
    this.ejecutar(this.servicio.abrirCaja(cajaId), 'Sesión abierta');
  }

  cerrar(): void {
    this.ejecutar(this.servicio.cerrarCaja(), 'Sesión cerrada');
  }

  atender(turno: Turno): void {
    this.ejecutar(this.servicio.atender(turno.id), `Turno ${turno.codigo} atendido`);
  }
}