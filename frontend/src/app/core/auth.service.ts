import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { LoginResponse, Role } from '../models';

const KEY = 'ems_user';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  user = signal<LoginResponse | null>(this.load());

  private load(): LoginResponse | null {
    try {
      const raw = localStorage.getItem(KEY);
      if (!raw) return null;
      const u = JSON.parse(raw) as LoginResponse;
      return new Date(u.expiresAt) > new Date() ? u : null;
    } catch {
      return null;
    }
  }

  login(username: string, password: string) {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/auth/login`, { username, password })
      .pipe(tap(u => {
        localStorage.setItem(KEY, JSON.stringify(u));
        this.user.set(u);
      }));
  }

  logout() {
    localStorage.removeItem(KEY);
    this.user.set(null);
    this.router.navigate(['/login']);
  }

  token(): string | null { return this.user()?.token ?? null; }
  isLoggedIn(): boolean { return this.user() !== null; }
  hasRole(...roles: Role[]): boolean {
    const u = this.user();
    return !!u && roles.includes(u.role);
  }
}
