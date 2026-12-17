import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ApiService } from '../core/api.service';
import { AuthService } from '../core/auth.service';
import { errMsg } from '../core/auth.interceptor';
import { Employee, Project } from '../models';

@Component({
  selector: 'app-projects',
  standalone: true,
  imports: [ReactiveFormsModule],
  template: `
    <div class="card">
      <h2>Projects</h2>
      @if (error()) { <div class="error">{{ error() }}</div> }
      @if (canEdit()) {
        <div class="toolbar"><button class="secondary" (click)="startNew()">+ Add project</button></div>
      }

      @if (showForm()) {
        <form [formGroup]="form" (ngSubmit)="save()" class="card" style="background:#f9fafb">
          <div class="grid">
            <div><label>Name</label><input formControlName="name">
              @if (form.controls.name.touched && form.controls.name.invalid) { <div class="field-error">Required (max 100).</div> }</div>
            <div><label>Status</label><select formControlName="status">
              <option value="Planned">Planned</option><option value="Active">Active</option><option value="Completed">Completed</option></select></div>
            <div><label>Start date</label><input type="date" formControlName="startDate">
              @if (form.controls.startDate.touched && form.controls.startDate.invalid) { <div class="field-error">Required.</div> }</div>
            <div><label>End date (optional)</label><input type="date" formControlName="endDate"></div>
          </div>
          <label style="margin-top:10px">Description</label>
          <textarea rows="2" formControlName="description"></textarea>
          <div class="actions" style="margin-top:12px">
            <button type="submit">{{ editing() ? 'Update' : 'Create' }}</button>
            <button type="button" class="secondary" (click)="showForm.set(false)">Cancel</button>
          </div>
        </form>
      }

      @for (p of projects(); track p.id) {
        <div class="card" style="border-left:4px solid #2563eb">
          <div class="toolbar" style="margin-bottom:4px">
            <b>{{ p.name }}</b><span class="badge">{{ p.status }}</span>
            <span class="muted">{{ p.startDate.substring(0, 10) }} → {{ p.endDate ? p.endDate.substring(0, 10) : 'ongoing' }} · {{ p.taskCount }} tasks</span>
            <span class="spacer"></span>
            @if (canEdit()) { <button (click)="edit(p)">Edit</button> }
            @if (canDelete()) { <button class="danger" (click)="remove(p)">Delete</button> }
          </div>
          <div class="muted">{{ p.description }}</div>
          <div style="margin-top:8px">
            <b>Team:</b>
            @for (m of p.employees; track m.id) {
              <span class="chip">{{ m.fullName }}
                @if (canEdit()) { <button (click)="unassign(p, m.id)" title="Remove">×</button> }
              </span>
            } @empty { <span class="muted">No employees assigned.</span> }
          </div>
          @if (canEdit()) {
            <div class="toolbar" style="margin-top:8px">
              <select #emp style="max-width:260px">
                <option value="">Select employee…</option>
                @for (e of employees(); track e.id) { <option [value]="e.id">{{ e.firstName }} {{ e.lastName }}</option> }
              </select>
              <button (click)="assign(p, emp.value)">Assign</button>
            </div>
          }
        </div>
      } @empty {
        <p class="muted">No projects yet.</p>
      }
    </div>
  `
})
export class ProjectsComponent implements OnInit {
  private api = inject(ApiService);
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);

  projects = signal<Project[]>([]);
  employees = signal<Employee[]>([]);
  error = signal('');
  editing = signal<Project | null>(null);
  showForm = signal(false);
  canEdit = computed(() => this.auth.hasRole('Admin', 'Manager'));
  canDelete = computed(() => this.auth.hasRole('Admin'));

  form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    description: [''],
    startDate: ['', Validators.required],
    endDate: [''],
    status: ['Planned' as Project['status']]
  });

  ngOnInit() {
    this.load();
    this.api.getEmployees().subscribe({ next: d => this.employees.set(d), error: e => this.error.set(errMsg(e)) });
  }

  load() {
    this.api.getProjects().subscribe({ next: d => this.projects.set(d), error: e => this.error.set(errMsg(e)) });
  }

  startNew() {
    this.editing.set(null);
    this.form.reset({ name: '', description: '', startDate: '', endDate: '', status: 'Planned' });
    this.showForm.set(true);
  }

  edit(p: Project) {
    this.editing.set(p);
    this.form.patchValue({
      name: p.name, description: p.description, status: p.status,
      startDate: p.startDate.substring(0, 10), endDate: p.endDate ? p.endDate.substring(0, 10) : ''
    });
    this.showForm.set(true);
  }

  save() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    const current = this.editing();
    const body = { ...v, endDate: v.endDate || null, version: current?.version };
    const req = current ? this.api.updateProject(current.id, body) : this.api.createProject(body);
    req.subscribe({
      next: () => { this.showForm.set(false); this.error.set(''); this.load(); },
      error: e => this.error.set(errMsg(e))
    });
  }

  remove(p: Project) {
    if (!confirm(`Delete project "${p.name}" and its tasks?`)) return;
    this.api.deleteProject(p.id).subscribe({ next: () => this.load(), error: e => this.error.set(errMsg(e)) });
  }

  assign(p: Project, employeeId: string) {
    if (!employeeId) return;
    this.api.assign(p.id, +employeeId).subscribe({
      next: () => { this.error.set(''); this.load(); },
      error: e => this.error.set(errMsg(e))
    });
  }

  unassign(p: Project, employeeId: number) {
    this.api.unassign(p.id, employeeId).subscribe({ next: () => this.load(), error: e => this.error.set(errMsg(e)) });
  }
}
