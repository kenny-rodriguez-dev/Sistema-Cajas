import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
    selector: 'app-login',
    standalone: true,

    imports: [ReactiveFormsModule, RouterLink],

    templateUrl: './login.html',
})
export class Login {
    private fb = inject(FormBuilder);
    private auth = inject(AuthService);
    private router = inject(Router);

    error = signal<string | null>(null);
    enviando = signal(false);

    // Solo reviso que los campos no estén vacíos.
    formulario = this.fb.nonNullable.group({
        username: ['', [Validators.required]],
        password: ['', [Validators.required]],
    });

    entrar(): void {
        if (this.formulario.invalid) {
            // Muestra los errores de los campos vacíos.
            this.formulario.markAllAsTouched();
            this.error.set('Ingresa tu usuario y tu contraseña');
            return;
        }

        this.enviando.set(true);
        this.error.set(null);

        const { username, password } = this.formulario.getRawValue();

        this.auth.login(username, password).subscribe({
            next: () => {
                this.router.navigate(['/bienvenida']);
            },

            error: (e) => {
                // status 0: el servidor no responde. Los demás errores traen su mensaje.
                this.error.set(
                    e.status === 0
                        ? 'No se pudo conectar con el servidor'
                        : (e.error?.mensaje ?? 'No se pudo iniciar sesión')
                );
                this.enviando.set(false);
            },
        });
    }
}