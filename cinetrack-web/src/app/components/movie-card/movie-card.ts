import { Component, input, output } from '@angular/core';
import { Movie } from '../../models';
import { Poster } from '../poster/poster';

@Component({
  selector: 'app-movie-card',
  standalone: true,
  imports: [Poster],
  template: `
    <button class="card" (click)="open.emit()">
      <div class="card-poster">
        <app-poster [url]="movie().posterUrl" [title]="movie().title" />
        <span class="card-rating">★ {{ movie().averageRating.toFixed(1) }}</span>
      </div>
      <div class="card-body">
        <h3>{{ movie().title }}</h3>
        <p class="card-meta">{{ movie().year }} · {{ movie().genre }}</p>
      </div>
    </button>
  `,
})
export class MovieCard {
  movie = input.required<Movie>();
  open = output<void>();
}
