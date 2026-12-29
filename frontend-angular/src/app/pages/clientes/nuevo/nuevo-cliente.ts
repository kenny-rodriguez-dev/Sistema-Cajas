import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { ClientesService } from '../../../services/clientes.service';

// Formulario para registrar un cliente.
@Component({
  selector: 'app-nuevo-cliente',
  imports: [ReactiveFormsModule],
  templateUrl: './nuevo-cliente.html',
})
export class NuevoCliente {
  private fb = inject(FormBuilder);
  private servicio = inject(ClientesService);

  exito = signal<string | null>(null);
  mensajeError = signal<string | null>(null);
  enviando = signal(false);

  formulario = this.fb.nonNullable.group({
    nombres: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],
    apellidos: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(50)]],

    // Mismas reglas que el DTO del backend.
    identificacion: ['', [
      Validators.required,
      Validators.minLength(10),
      Validators.maxLength(13),
      Validators.pattern(/^[0-9]+$/),
    ]],

    correo: ['', [Validators.required, Validators.email, Validators.maxLength(120)]],

    telefono: ['', [
      Validators.required,
      Validators.minLength(10),
      Validators.maxLength(13),
      Validators.pattern(/^09[0-9]+$/),
    ]],

    direccion: ['', [Validators.required, Validators.minLength(20), Validators.maxLength(100)]],
    referenciaDireccion: ['', [Validators.required, Validators.minLength(20), Validators.maxLength(100)]],
  });

  // Mensaje para cada campo que tiene un patrón.
  private mensajesPatron: Record<string, string> = {
    identificacion: 'Solo puede contener números',
    telefono: 'Debe empezar con 09 y contener solo números',
  };

  // Mensaje de error de un campo.
  mensajeDe(campo: string): string | null {
    const control = this.formulario.get(campo);
    // Solo muestra el error si el usuario ya pasó por el campo.
    if (!control || !control.touched || !control.errors) return null;

    const e = control.errors;

    // Primero el error que mandó el backend.
    if (e['servidor']) return e['servidor'];

    if (e['required']) return 'Este campo es obligatorio';
    if (e['minlength']) return `Debe tener al menos ${e['minlength'].requiredLength} caracteres`;
    if (e['maxlength']) return `Debe tener como máximo ${e['maxlength'].requiredLength} caracteres`;

    if (e['email']) return 'El correo no tiene un formato válido';
    if (e['pattern']) return this.mensajesPatron[campo] ?? 'Formato inválido';

    return null;
  }

  guardar(): void {
    this.exito.set(null);
    this.mensajeError.set(null);

    if (this.formulario.invalid) {
      // Marca todos los campos para mostrar sus errores.
      this.formulario.markAllAsTouched();
      this.mensajeError.set('Revisa los campos marcados en rojo');
      return;
    }

    this.enviando.set(true);

    this.servicio.crear(this.formulario.getRawValue()).subscribe({
      next: (respuesta) => {
        this.exito.set(`Cliente creado correctamente (id ${respuesta.id})`);
        // Deja el formulario vacío y sin errores.
        this.formulario.reset();
        this.enviando.set(false);
      },

      error: (e: HttpErrorResponse) => {
        this.enviando.set(false);

        if (e.status === 400 && e.error?.errors) {
          this.pegarErroresDelServidor(e.error.errors);
          this.mensajeError.set('El servidor rechazó algunos campos');
          return;
        }

        if (e.status === 409) {
          // 409: la identificación ya está registrada.
          this.mensajeError.set(e.error?.mensaje ?? 'Esa identificación ya está registrada');
          return;
        }

        if (e.status === 403) {
          this.mensajeError.set('Tu rol no tiene permiso para registrar clientes');
          return;
        }

        // status 0: el servidor no responde.
        this.mensajeError.set(
          e.status === 0
            ? 'No se pudo conectar con el servidor'
            : `Error inesperado (${e.status})`
        );
      },
    });
  }

  // Muestra en cada campo el error que mandó el backend.
  private pegarErroresDelServidor(errores: Record<string, string[]>): void {
    for (const [clave, mensajes] of Object.entries(errores)) {
      // El backend manda los nombres con la primera letra en mayúscula.
      const campo = clave.charAt(0).toLowerCase() + clave.slice(1);

      const control = this.formulario.get(campo);
      if (control) {
        // Pongo el error del backend en el campo que corresponde.
        control.setErrors({ servidor: mensajes[0] });

        control.markAsTouched();
      }
    }
  }
}