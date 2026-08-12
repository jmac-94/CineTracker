export interface Genre {
  id: number;
  name: string;
}

export interface Movie {
  id: number;
  title: string;
  year: number;
  genre: string;
  averageRating: number;
  posterUrl: string | null;
}

export interface Review {
  id: number;
  rating: number;
  comment: string | null;
  createdAt: string;
}

export interface MovieDetail extends Movie {
  reviews: Review[];
}

export interface Filters {
  genre?: string;
  minYear?: number;
  minRating?: number;
}
