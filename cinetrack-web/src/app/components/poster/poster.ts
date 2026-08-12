import { Component, computed, inject, input, signal } from '@angular/core';
import { MovieService } from '../../services/movie';

@Component({
  selector: 'app-poster',
  standalone: true,
  template: `
    @if (src() && !failed()) {
      <img [src]="src()" [alt]="title()" (error)="failed.set(true)" />
    } @else {
      <div class="poster-fallback">🎬</div>
    }
  `,
})
export class Poster {
  private movies = inject(MovieService);

  url = input<string | null>(null);
  title = input<string>('');

  failed = signal(false);
  src = computed(() => this.movies.posterSrc(this.url()));
}
