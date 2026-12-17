import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideRouter, Router, UrlTree } from '@angular/router';
import { AuthService } from './auth.service';
import { authGuard, roleGuard } from './guards';

describe('guards', () => {
  let auth: AuthService;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideRouter([])] });
    auth = TestBed.inject(AuthService);
  });

  const run = (guard: any) => TestBed.runInInjectionContext(() => guard({} as any, {} as any));

  it('authGuard redirects anonymous users to /login', () => {
    const result = run(authGuard) as UrlTree;
    expect(TestBed.inject(Router).serializeUrl(result)).toBe('/login');
  });

  it('authGuard allows logged-in users', () => {
    auth.user.set({ token: 't', username: 'u', role: 'Employee', expiresAt: new Date(Date.now() + 60000).toISOString() });
    expect(run(authGuard)).toBeTrue();
  });

  it('roleGuard blocks users without the role', () => {
    auth.user.set({ token: 't', username: 'u', role: 'Employee', expiresAt: new Date(Date.now() + 60000).toISOString() });
    expect(run(roleGuard('Admin'))).not.toBeTrue();
  });
});
