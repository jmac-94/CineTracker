import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { API_BASE } from '../api.config';
import { Genre, Movie, MovieDetail, Filters } from '../models';

@Injectable({ providedIn: 'root' })
export class MovieService {
  private http = inject(HttpClient);

  getGenres() {
    return this.http.get<Genre[]>(`${API_BASE}/api/genres`);
  }

  getRecommendations(f: Filters) {
    let params = new HttpParams().set('top', '50');
    if (f.genre) params = params.set('genre', f.genre);
    if (f.minYear) params = params.set('minYear', f.minYear);
    if (f.minRating) params = params.set('minRating', f.minRating);
    return this.http.get<Movie[]>(`${API_BASE}/api/recommendations`, { params });
  }

  getMovie(id: number) {
    return this.http.get<MovieDetail>(`${API_BASE}/api/movies/${id}`);
  }

  postReview(movieId: number, rating: number, comment: string) {
    return this.http.post(`${API_BASE}/api/reviews`, {
      movieId,
      rating,
      comment: comment.trim() || null,
    });
  }

  posterSrc(url: string | null): string | null {
    return !url ? null : url.startsWith('/') ? API_BASE + url : url;
  }
}
