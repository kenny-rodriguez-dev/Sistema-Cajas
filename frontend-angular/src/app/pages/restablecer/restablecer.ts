import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators,
} from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../services/auth.service';

// Revisa que las dos contraseñas sean iguales.
function clavesIguales(grupo: AbstractControl): ValidationErrors | null {
  const a = grupo.get('password')?.value;
  const b = grupo.get('confirmacion')?.value;
  if (!a || !b) return null;
  return a === b ? null : { noCoinciden: true };
}

// Pantalla para poner la contraseña nueva.
@Component({
  selector: 'app-restablecer',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './restablecer.html',
})
export class Restablecer {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);
  private ruta = inject(ActivatedRoute);

  // El token llega en la URL del enlace.
  token = this.ruta.snapshot.queryParamMap.get('token') ?? '';

  listo = signal(false);
  error = signal<string | null>(null);
  enviando = signal(false);

  formulario = this.fb.nonNullable.group(
    {
      // Mismas reglas que al crear un usuario.
      password: ['', [
        Validators.required,
        Validators.minLength(8),
        Validators.maxLength(30),
        Validators.pattern(/^(?=.*[0-9])(?=.*[A-Z]).+$/),
      ]],
      confirmacion: ['', [Validators.required]],
    },
    { validators: clavesIguales }
  );

  constructor() {
    if (!this.token) {
      this.error.set('El enlace está incompleto. Solicita uno nuevo.');
    }
  }

  enviar(): void {
    if (!this.token) return;

    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      this.error.set(
        this.formulario.errors?.['noCoinciden']
          ? 'Las contraseñas no coinciden'
          : 'Revisa los requisitos de la contraseña'
      );
      return;
    }

    this.enviando.set(true);
    this.error.set(null);

    this.auth.restablecer(this.token, this.formulario.getRawValue().password).subscribe({
      next: () => {
        this.listo.set(true);
        this.enviando.set(false);
        // Espero 3 segundos y voy al login.
        setTimeout(() => this.router.navigate(['/login']), 3000);
      },
      error: (e: HttpErrorResponse) => {
        this.enviando.set(false);

        const errores = e.error?.errors;
        // El error puede venir en una lista o como un solo mensaje.
        this.error.set(
          errores
            ? Object.values(errores as Record<string, string[]>).flat().join(' ')
            : (e.error?.mensaje ?? 'No se pudo restablecer la contraseña')
        );
      },
    });
  }
}