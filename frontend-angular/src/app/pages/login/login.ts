import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../services/auth.service';

// Pantalla para entrar.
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
    demora = signal(false);

    // Usuarios de prueba. Son públicos, están en el README.
    cuentas = [
        { rol: 'Administrador', username: 'admin0001', password: 'Admin1234' },
        { rol: 'Gestor', username: 'gestor0001', password: 'Gestor1234' },
        { rol: 'Cajero', username: 'cajero0001', password: 'Cajero1234' },
    ];

    // Solo reviso que los campos no estén vacíos.
    formulario = this.fb.nonNullable.group({
        username: ['', [Validators.required]],
        password: ['', [Validators.required]],
    });

    // Entra con una cuenta de prueba.
    entrarCon(cuenta: { username: string; password: string }): void {
        this.formulario.setValue({ username: cuenta.username, password: cuenta.password });
        this.entrar();
    }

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

        // El servidor gratuito se apaga cuando nadie lo usa. Si demora, aviso que está encendiendo.
        const aviso = setTimeout(() => this.demora.set(true), 4000);

        this.auth.login(username, password).pipe(
            finalize(() => {
                clearTimeout(aviso);
                this.demora.set(false);
            })
        ).subscribe({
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