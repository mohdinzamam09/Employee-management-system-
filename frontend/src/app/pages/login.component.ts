import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../core/auth.service';
import { errMsg } from '../core/auth.interceptor';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule],
  template: `
    <div class="card login">
      <h2>Employee Management System</h2>
      @if (error()) { <div class="error">{{ error() }}</div> }
      <form [formGroup]="form" (ngSubmit)="submit()">
        <label for="u">Username</label>
        <input id="u" formControlName="username" autocomplete="username">
        @if (form.controls.username.touched && form.controls.username.invalid) {
          <div class="field-error">Username is required.</div>
        }
        <label for="p" style="margin-top:10px">Password</label>
        <input id="p" type="password" formControlName="password" autocomplete="current-password">
        @if (form.controls.password.touched && form.controls.password.invalid) {
          <div class="field-error">Password is required.</div>
        }
        <button type="submit" style="margin-top:14px;width:100%" [disabled]="loading()">Login</button>
      </form>
      <p class="muted">Demo: admin / Admin&#64;123 &nbsp;|&nbsp; manager / Manager&#64;123 &nbsp;|&nbsp; employee / Employee&#64;123</p>
    </div>
  `
})
export class LoginComponent {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);

  error = signal('');
  loading = signal(false);
  form = this.fb.nonNullable.group({
    username: ['', Validators.required],
    password: ['', Validators.required]
  });

  submit() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.loading.set(true);
    const { username, password } = this.form.getRawValue();
    this.auth.login(username, password).subscribe({
      next: () => this.router.navigate(['/employees']),
      error: e => { this.error.set(errMsg(e)); this.loading.set(false); }
    });
  }
}
