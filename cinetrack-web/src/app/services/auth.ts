import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { API_BASE } from '../api.config';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private key = 'cinetracker_token';

  readonly authed = signal<boolean>(!!localStorage.getItem(this.key));

  async login(username: string, password: string): Promise<void> {
    const res = await firstValueFrom(
      this.http.post<{ token: string }>(`${API_BASE}/api/auth/login`, { username, password }),
    );
    localStorage.setItem(this.key, res.token);
    this.authed.set(true);
  }

  logout(): void {
    localStorage.removeItem(this.key);
    this.authed.set(false);
  }
}
