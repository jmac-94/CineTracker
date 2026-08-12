import { Component, input, output } from '@angular/core';
import { Filters as FilterValues, Genre } from '../../models';

@Component({
  selector: 'app-filters',
  standalone: true,
  template: `
    <div class="filters">
      <label>
        Género
        <select (change)="onGenre($event)">
          <option value="">Todos</option>
          @for (g of genres(); track g.id) {
            <option [value]="g.name">{{ g.name }}</option>
          }
        </select>
      </label>

      <label>
        Desde año
        <select (change)="onYear($event)">
          <option value="">Cualquiera</option>
          @for (y of years; track y) {
            <option [value]="y">{{ y }}</option>
          }
        </select>
      </label>

      <label>
        Rating mínimo
        <select (change)="onRating($event)">
          <option value="">Cualquiera</option>
          <option value="3">★ 3+</option>
          <option value="4">★ 4+</option>
          <option value="4.5">★ 4.5+</option>
        </select>
      </label>
    </div>
  `,
})
export class Filters {
  genres = input<Genre[]>([]);
  value = input<FilterValues>({});
  filtersChange = output<FilterValues>();

  readonly years = [1970, 1980, 1990, 2000, 2010, 2020];

  private emit(patch: Partial<FilterValues>) {
    this.filtersChange.emit({ ...this.value(), ...patch });
  }

  onGenre(e: Event) {
    const v = (e.target as HTMLSelectElement).value;
    this.emit({ genre: v || undefined });
  }
  onYear(e: Event) {
    const v = (e.target as HTMLSelectElement).value;
    this.emit({ minYear: v ? +v : undefined });
  }
  onRating(e: Event) {
    const v = (e.target as HTMLSelectElement).value;
    this.emit({ minRating: v ? +v : undefined });
  }
}
