import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';

// Pide el enlace para cambiar la contraseña.
@Component({
  selector: 'app-recuperar',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './recuperar.html',
})
export class Recuperar {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);

  enviado = signal(false);
  error = signal<string | null>(null);
  enviando = signal(false);

  formulario = this.fb.nonNullable.group({
    correo: ['', [Validators.required, Validators.email]],
  });

  enviar(): void {
    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      this.error.set('Ingresa un correo válido');
      return;
    }

    this.enviando.set(true);
    this.error.set(null);

    this.auth.recuperar(this.formulario.getRawValue().correo).subscribe({
      // Muestro el mismo mensaje exista o no el correo, para no revelar
      // qué cuentas hay registradas.
      next: () => {
        this.enviado.set(true);
        this.enviando.set(false);
      },

      error: () => {
        this.error.set('No se pudo procesar la solicitud');
        this.enviando.set(false);
      },
    });
  }
}