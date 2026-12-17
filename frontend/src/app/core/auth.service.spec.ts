import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { AuthService } from './auth.service';
import { environment } from '../../environments/environment';

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])]
    });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  it('stores the user and token after login', () => {
    service.login('admin', 'Admin@123').subscribe();
    const req = http.expectOne(`${environment.apiUrl}/auth/login`);
    expect(req.request.method).toBe('POST');
    req.flush({ token: 'abc', username: 'admin', role: 'Admin', expiresAt: new Date(Date.now() + 60000).toISOString() });

    expect(service.isLoggedIn()).toBeTrue();
    expect(service.token()).toBe('abc');
    expect(service.hasRole('Admin')).toBeTrue();
    expect(service.hasRole('Employee')).toBeFalse();
  });

  it('clears the user on logout', () => {
    service.user.set({ token: 't', username: 'u', role: 'Manager', expiresAt: new Date(Date.now() + 60000).toISOString() });
    service.logout();
    expect(service.isLoggedIn()).toBeFalse();
  });
});
