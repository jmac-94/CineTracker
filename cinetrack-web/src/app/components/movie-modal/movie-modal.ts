import { Component, effect, inject, input, output, signal } from '@angular/core';
import { MovieService } from '../../services/movie';
import { MovieDetail } from '../../models';
import { Poster } from '../poster/poster';
import { ReviewForm } from '../review-form/review-form';

@Component({
  selector: 'app-movie-modal',
  standalone: true,
  imports: [Poster, ReviewForm],
  template: `
    <div class="overlay" (click)="close.emit()">
      <div class="modal" (click)="$event.stopPropagation()">
        <button class="modal-close" (click)="close.emit()" aria-label="Cerrar">✕</button>

        @if (loading()) {
          <p class="muted">Cargando cinta…</p>
        }
        @if (error()) {
          <p class="error">{{ error() }}</p>
        }

        @if (detail(); as d) {
          <div class="modal-head">
            <div class="modal-poster">
              <app-poster [url]="d.posterUrl" [title]="d.title" />
            </div>
            <div>
              <h2>{{ d.title }}</h2>
              <div class="meta">{{ d.year }} · {{ d.genre }}</div>
              <div class="big-rating">★ {{ d.averageRating.toFixed(1) }}</div>
            </div>
          </div>

          <div class="section-title">Reseñas ({{ d.reviews.length }})</div>
          @if (d.reviews.length === 0) {
            <p class="muted">Aún no hay reseñas. ¡Sé el primero!</p>
          }
          @for (r of d.reviews; track r.id) {
            <div class="review">
              <span class="stars-static">{{ stars(r.rating) }}</span>
              @if (r.comment) {
                <p>{{ r.comment }}</p>
              }
            </div>
          }

          <div class="section-title">Deja tu reseña</div>
          <app-review-form
            [movieId]="id()"
            [authed]="authed()"
            (requireLogin)="requireLogin.emit()"
            (submitted)="onSubmitted()"
          />
        }
      </div>
    </div>
  `,
})
export class MovieModal {
  private movies = inject(MovieService);

  id = input.required<number>();
  authed = input.required<boolean>();
  requireLogin = output<void>();
  close = output<void>();
  changed = output<void>();

  detail = signal<MovieDetail | null>(null);
  loading = signal(true);
  error = signal<string | null>(null);

  constructor() {
    effect(() => this.load(this.id()));
  }

  private load(id: number) {
    this.loading.set(true);
    this.error.set(null);
    this.movies.getMovie(id).subscribe({
      next: (d) => this.detail.set(d),
      error: () => {
        this.error.set('No se pudo cargar la película.');
        this.loading.set(false);
      },
      complete: () => this.loading.set(false),
    });
  }

  onSubmitted() {
    this.load(this.id());
    this.changed.emit();
    setTimeout(() => {
      this.load(this.id());
      this.changed.emit();
    }, 700);
  }

  stars(n: number) {
    return '★'.repeat(n);
  }
}
