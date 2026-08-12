import { Component, effect, inject, signal } from '@angular/core';
import { MovieService } from './services/movie';
import { AuthService } from './services/auth';
import { Filters as FilterValues, Genre, Movie } from './models';
import { Filters } from './components/filters/filters';
import { MovieCard } from './components/movie-card/movie-card';
import { MovieModal } from './components/movie-modal/movie-modal';
import { LoginModal } from './components/login-modal/login-modal';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [Filters, MovieCard, MovieModal, LoginModal],
  templateUrl: './app.html',
})
export class App {
  private movies = inject(MovieService);
  readonly auth = inject(AuthService);

  genres = signal<Genre[]>([]);
  list = signal<Movie[]>([]);
  filters = signal<FilterValues>({});
  loading = signal(true);
  error = signal<string | null>(null);
  selected = signal<number | null>(null);
  showLogin = signal(false);

  constructor() {
    this.movies.getGenres().subscribe({ next: (g) => this.genres.set(g), error: () => {} });
    effect(() => this.load(this.filters()));
  }

  load(f: FilterValues) {
    this.loading.set(true);
    this.error.set(null);
    this.movies.getRecommendations(f).subscribe({
      next: (m) => this.list.set(m),
      error: () => {
        this.error.set('No se pudo conectar con la API. ¿Está el backend en :5080?');
        this.loading.set(false);
      },
      complete: () => this.loading.set(false),
    });
  }
}
