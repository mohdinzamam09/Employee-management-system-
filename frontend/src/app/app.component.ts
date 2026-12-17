import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    @if (auth.isLoggedIn()) {
      <nav class="nav">
        <b>EMS</b>
        <a routerLink="/employees" routerLinkActive="active">Employees</a>
        <a routerLink="/projects" routerLinkActive="active">Projects</a>
        <a routerLink="/tasks" routerLinkActive="active">Tasks</a>
        @if (auth.hasRole('Admin', 'Manager')) {
          <a routerLink="/performance" routerLinkActive="active">Performance</a>
        }
        <span class="spacer"></span>
        <span>{{ auth.user()?.username }} ({{ auth.user()?.role }})</span>
        <button class="secondary" (click)="auth.logout()">Logout</button>
      </nav>
    }
    <main class="container"><router-outlet /></main>
  `
})
export class AppComponent {
  auth = inject(AuthService);
}
