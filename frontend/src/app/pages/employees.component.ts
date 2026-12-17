import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ApiService } from '../core/api.service';
import { AuthService } from '../core/auth.service';
import { errMsg } from '../core/auth.interceptor';
import { Employee } from '../models';

@Component({
  selector: 'app-employees',
  standalone: true,
  imports: [ReactiveFormsModule],
  template: `
    <div class="card">
      <h2>Employees</h2>
      @if (error()) { <div class="error">{{ error() }}</div> }
      <div class="toolbar">
        <input placeholder="Search name or email" [formControl]="search" (keyup.enter)="load()">
        <button (click)="load()">Search</button>
        @if (canEdit()) { <button class="secondary" (click)="startNew()">+ Add employee</button> }
      </div>

      @if (showForm()) {
        <form [formGroup]="form" (ngSubmit)="save()" class="card" style="background:#f9fafb">
          <div class="grid">
            <div><label>First name</label><input formControlName="firstName">
              @if (invalid('firstName')) { <div class="field-error">Required (max 50).</div> }</div>
            <div><label>Last name</label><input formControlName="lastName">
              @if (invalid('lastName')) { <div class="field-error">Required (max 50).</div> }</div>
            <div><label>Email</label><input formControlName="email">
              @if (invalid('email')) { <div class="field-error">Enter a valid email.</div> }</div>
            <div><label>Department</label><input formControlName="department">
              @if (invalid('department')) { <div class="field-error">Required.</div> }</div>
            <div><label>Position</label><input formControlName="position">
              @if (invalid('position')) { <div class="field-error">Required.</div> }</div>
            <div><label>Salary</label><input type="number" formControlName="salary">
              @if (invalid('salary')) { <div class="field-error">Must be greater than 0.</div> }</div>
            <div><label>Hire date</label><input type="date" formControlName="hireDate">
              @if (invalid('hireDate')) { <div class="field-error">Required.</div> }</div>
            <div><label>Active</label><select formControlName="isActive">
              <option [ngValue]="true">Yes</option><option [ngValue]="false">No</option></select></div>
          </div>
          <div class="actions" style="margin-top:12px">
            <button type="submit">{{ editing() ? 'Update' : 'Create' }}</button>
            <button type="button" class="secondary" (click)="showForm.set(false)">Cancel</button>
          </div>
        </form>
      }

      <table>
        <thead><tr><th>Name</th><th>Email</th><th>Department</th><th>Position</th><th>Salary</th><th>Hired</th><th>Status</th><th></th></tr></thead>
        <tbody>
          @for (e of employees(); track e.id) {
            <tr>
              <td>{{ e.firstName }} {{ e.lastName }}</td>
              <td>{{ e.email }}</td>
              <td>{{ e.department }}</td>
              <td>{{ e.position }}</td>
              <td>{{ e.salary }}</td>
              <td>{{ e.hireDate.substring(0, 10) }}</td>
              <td><span class="badge">{{ e.isActive ? 'Active' : 'Inactive' }}</span></td>
              <td class="actions">
                @if (canEdit()) { <button (click)="edit(e)">Edit</button> }
                @if (canDelete()) { <button class="danger" (click)="remove(e)">Delete</button> }
              </td>
            </tr>
          } @empty {
            <tr><td colspan="8" class="muted">No employees found.</td></tr>
          }
        </tbody>
      </table>
    </div>
  `
})
export class EmployeesComponent implements OnInit {
  private api = inject(ApiService);
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);

  employees = signal<Employee[]>([]);
  error = signal('');
  editing = signal<Employee | null>(null);
  showForm = signal(false);
  search = new FormControl('', { nonNullable: true });
  canEdit = computed(() => this.auth.hasRole('Admin', 'Manager'));
  canDelete = computed(() => this.auth.hasRole('Admin'));

  form = this.fb.nonNullable.group({
    firstName: ['', [Validators.required, Validators.maxLength(50)]],
    lastName: ['', [Validators.required, Validators.maxLength(50)]],
    email: ['', [Validators.required, Validators.email]],
    department: ['', Validators.required],
    position: ['', Validators.required],
    salary: [0, [Validators.required, Validators.min(1)]],
    hireDate: ['', Validators.required],
    isActive: [true]
  });

  ngOnInit() { this.load(); }

  invalid(name: keyof typeof this.form.controls) {
    const c = this.form.controls[name];
    return c.touched && c.invalid;
  }

  load() {
    this.api.getEmployees(this.search.value).subscribe({
      next: d => this.employees.set(d),
      error: e => this.error.set(errMsg(e))
    });
  }

  startNew() {
    this.editing.set(null);
    this.form.reset({ firstName: '', lastName: '', email: '', department: '', position: '', salary: 0, hireDate: '', isActive: true });
    this.showForm.set(true);
  }

  edit(e: Employee) {
    this.editing.set(e);
    this.form.patchValue({ ...e, hireDate: e.hireDate.substring(0, 10) });
    this.showForm.set(true);
  }

  save() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const current = this.editing();
    const body = { ...this.form.getRawValue(), version: current?.version };
    const req = current ? this.api.updateEmployee(current.id, body) : this.api.createEmployee(body);
    req.subscribe({
      next: () => { this.showForm.set(false); this.error.set(''); this.load(); },
      error: e => this.error.set(errMsg(e))
    });
  }

  remove(e: Employee) {
    if (!confirm(`Delete ${e.firstName} ${e.lastName}?`)) return;
    this.api.deleteEmployee(e.id).subscribe({
      next: () => this.load(),
      error: err => this.error.set(errMsg(err))
    });
  }
}
