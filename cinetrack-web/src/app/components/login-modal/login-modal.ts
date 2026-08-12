import { Component, inject, output, signal } from '@angular/core';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-login-modal',
  standalone: true,
  template: `
    <div class="overlay" (click)="close.emit()">
      <div class="modal login-modal" (click)="$event.stopPropagation()">
        <button class="modal-close" (click)="close.emit()" aria-label="Cerrar">✕</button>
        <h2>Acceso VIP</h2>
        <p class="muted">Demo: <b>admin</b> / <b>cinetrack123</b></p>
        <form class="review-form" (submit)="submit($event)">
          <input
            class="text-input"
            placeholder="Usuario"
            autocomplete="username"
            [value]="username()"
            (input)="username.set($any($event.target).value)"
          />
          <input
            class="text-input"
            type="password"
            placeholder="Contraseña"
            autocomplete="current-password"
            [value]="password()"
            (input)="password.set($any($event.target).value)"
          />
          <button class="btn" [disabled]="busy()">{{ busy() ? 'Entrando…' : 'Entrar' }}</button>
          @if (error()) {
            <p class="error">{{ error() }}</p>
          }
        </form>
      </div>
    </div>
  `,
})
export class LoginModal {
  private auth = inject(AuthService);

  close = output<void>();
  success = output<void>();

  username = signal('admin');
  password = signal('cinetrack123');
  busy = signal(false);
  error = signal<string | null>(null);

  async submit(e: Event) {
    e.preventDefault();
    this.busy.set(true);
    this.error.set(null);
    try {
      await this.auth.login(this.username(), this.password());
      this.success.emit();
    } catch {
      this.error.set('Credenciales inválidas.');
    } finally {
      this.busy.set(false);
    }
  }
}
