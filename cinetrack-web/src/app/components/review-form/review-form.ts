import { Component, inject, input, output, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { MovieService } from '../../services/movie';

@Component({
  selector: 'app-review-form',
  standalone: true,
  template: `
    @if (!authed()) {
      <p class="muted">
        Inicia sesión para dejar una reseña.
        <button class="link-btn" (click)="requireLogin.emit()">Entrar</button>
      </p>
    } @else {
      <form class="review-form" (submit)="submit($event)">
        <div class="stars">
          @for (n of [1, 2, 3, 4, 5]; track n) {
            <button type="button" [class]="n <= rating() ? 'star on' : 'star'" (click)="rating.set(n)">★</button>
          }
        </div>
        <textarea
          placeholder="Escribe tu reseña…"
          maxlength="500"
          [value]="comment()"
          (input)="comment.set($any($event.target).value)"
        ></textarea>
        <button class="btn" [disabled]="busy()">{{ busy() ? 'Enviando…' : 'Dejar reseña' }}</button>
        @if (error()) {
          <p class="error">{{ error() }}</p>
        }
      </form>
    }
  `,
})
export class ReviewForm {
  private movies = inject(MovieService);

  movieId = input.required<number>();
  authed = input.required<boolean>();
  requireLogin = output<void>();
  submitted = output<void>();

  rating = signal(5);
  comment = signal('');
  busy = signal(false);
  error = signal<string | null>(null);

  async submit(e: Event) {
    e.preventDefault();
    this.busy.set(true);
    this.error.set(null);
    try {
      await firstValueFrom(this.movies.postReview(this.movieId(), this.rating(), this.comment()));
      this.comment.set('');
      this.rating.set(5);
      this.submitted.emit();
    } catch (err) {
      if (err instanceof HttpErrorResponse && err.status === 401) {
        this.error.set('Tu sesión expiró. Inicia sesión de nuevo.');
        this.requireLogin.emit();
      } else {
        this.error.set('No se pudo enviar la reseña.');
      }
    } finally {
      this.busy.set(false);
    }
  }
}
