import { Routes } from '@angular/router';
import { authGuard, roleGuard } from './core/guards';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./pages/login.component').then(m => m.LoginComponent) },
  { path: 'employees', canActivate: [authGuard], loadComponent: () => import('./pages/employees.component').then(m => m.EmployeesComponent) },
  { path: 'projects', canActivate: [authGuard], loadComponent: () => import('./pages/projects.component').then(m => m.ProjectsComponent) },
  { path: 'tasks', canActivate: [authGuard], loadComponent: () => import('./pages/tasks.component').then(m => m.TasksComponent) },
  {
    path: 'performance',
    canActivate: [authGuard, roleGuard('Admin', 'Manager')],
    loadComponent: () => import('./pages/performance.component').then(m => m.PerformanceComponent)
  },
  { path: '', pathMatch: 'full', redirectTo: 'employees' },
  { path: '**', redirectTo: 'employees' }
];
