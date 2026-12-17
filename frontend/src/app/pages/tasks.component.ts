import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ApiService } from '../core/api.service';
import { AuthService } from '../core/auth.service';
import { errMsg } from '../core/auth.interceptor';
import { Employee, Project, TaskItem, TaskPriority, TaskState } from '../models';

@Component({
  selector: 'app-tasks',
  standalone: true,
  imports: [ReactiveFormsModule],
  template: `
    <div class="card">
      <h2>Tasks</h2>
      @if (error()) { <div class="error">{{ error() }}</div> }
      <div class="toolbar">
        <select [formControl]="projectFilter" (change)="load()" style="max-width:220px">
          <option [ngValue]="null">All projects</option>
          @for (p of projects(); track p.id) { <option [ngValue]="p.id">{{ p.name }}</option> }
        </select>
        <select [formControl]="statusFilter" (change)="load()" style="max-width:160px">
          <option value="">All statuses</option>
          <option value="Todo">Todo</option><option value="InProgress">InProgress</option><option value="Done">Done</option>
        </select>
        @if (canEdit()) { <button class="secondary" (click)="startNew()">+ Add task</button> }
      </div>

      @if (showForm()) {
        <form [formGroup]="form" (ngSubmit)="save()" class="card" style="background:#f9fafb">
          <div class="grid">
            <div><label>Title</label><input formControlName="title">
              @if (form.controls.title.touched && form.controls.title.invalid) { <div class="field-error">Required (max 150).</div> }</div>
            <div><label>Project</label><select formControlName="projectId">
              <option [ngValue]="null">Select…</option>
              @for (p of projects(); track p.id) { <option [ngValue]="p.id">{{ p.name }}</option> }</select>
              @if (form.controls.projectId.touched && form.controls.projectId.invalid) { <div class="field-error">Choose a project.</div> }</div>
            <div><label>Assignee</label><select formControlName="employeeId">
              <option [ngValue]="null">Unassigned</option>
              @for (e of employees(); track e.id) { <option [ngValue]="e.id">{{ e.firstName }} {{ e.lastName }}</option> }</select></div>
            <div><label>Priority</label><select formControlName="priority">
              <option value="Low">Low</option><option value="Medium">Medium</option><option value="High">High</option></select></div>
            <div><label>Status</label><select formControlName="status">
              <option value="Todo">Todo</option><option value="InProgress">InProgress</option><option value="Done">Done</option></select></div>
            <div><label>Due date</label><input type="date" formControlName="dueDate"></div>
          </div>
          <label style="margin-top:10px">Description</label>
          <textarea rows="2" formControlName="description"></textarea>
          <div class="actions" style="margin-top:12px">
            <button type="submit">{{ editing() ? 'Update' : 'Create' }}</button>
            <button type="button" class="secondary" (click)="showForm.set(false)">Cancel</button>
          </div>
        </form>
      }

      <table>
        <thead><tr><th>Title</th><th>Project</th><th>Assignee</th><th>Priority</th><th>Due</th><th>Status</th><th></th></tr></thead>
        <tbody>
          @for (t of tasks(); track t.id) {
            <tr>
              <td>{{ t.title }}</td>
              <td>{{ t.projectName }}</td>
              <td>{{ t.employeeName ?? '—' }}</td>
              <td><span class="badge">{{ t.priority }}</span></td>
              <td>{{ t.dueDate ? t.dueDate.substring(0, 10) : '—' }}</td>
              <td>
                <select #s style="width:130px" (change)="changeStatus(t, s.value)">
                  <option value="Todo" [selected]="t.status === 'Todo'">Todo</option>
                  <option value="InProgress" [selected]="t.status === 'InProgress'">InProgress</option>
                  <option value="Done" [selected]="t.status === 'Done'">Done</option>
                </select>
              </td>
              <td class="actions">
                @if (canEdit()) {
                  <button (click)="edit(t)">Edit</button>
                  <button class="danger" (click)="remove(t)">Delete</button>
                }
              </td>
            </tr>
          } @empty {
            <tr><td colspan="7" class="muted">No tasks found.</td></tr>
          }
        </tbody>
      </table>
    </div>
  `
})
export class TasksComponent implements OnInit {
  private api = inject(ApiService);
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);

  tasks = signal<TaskItem[]>([]);
  projects = signal<Project[]>([]);
  employees = signal<Employee[]>([]);
  error = signal('');
  editing = signal<TaskItem | null>(null);
  showForm = signal(false);
  canEdit = computed(() => this.auth.hasRole('Admin', 'Manager'));

  projectFilter = new FormControl<number | null>(null);
  statusFilter = new FormControl('', { nonNullable: true });

  form = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(150)]],
    description: [''],
    status: ['Todo' as TaskState],
    priority: ['Medium' as TaskPriority],
    dueDate: [''],
    projectId: [null as number | null, Validators.required],
    employeeId: [null as number | null]
  });

  ngOnInit() {
    this.api.getProjects().subscribe({ next: d => this.projects.set(d), error: e => this.error.set(errMsg(e)) });
    this.api.getEmployees().subscribe({ next: d => this.employees.set(d), error: e => this.error.set(errMsg(e)) });
    this.load();
  }

  load() {
    this.api.getTasks(this.projectFilter.value, this.statusFilter.value).subscribe({
      next: d => this.tasks.set(d),
      error: e => this.error.set(errMsg(e))
    });
  }

  startNew() {
    this.editing.set(null);
    this.form.reset({ title: '', description: '', status: 'Todo', priority: 'Medium', dueDate: '', projectId: null, employeeId: null });
    this.showForm.set(true);
  }

  edit(t: TaskItem) {
    this.editing.set(t);
    this.form.patchValue({
      title: t.title, description: t.description, status: t.status, priority: t.priority,
      dueDate: t.dueDate ? t.dueDate.substring(0, 10) : '', projectId: t.projectId, employeeId: t.employeeId ?? null
    });
    this.showForm.set(true);
  }

  save() {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.getRawValue();
    const current = this.editing();
    const body = { ...v, dueDate: v.dueDate || null, projectId: v.projectId as number, version: current?.version };
    const req = current ? this.api.updateTask(current.id, body) : this.api.createTask(body);
    req.subscribe({
      next: () => { this.showForm.set(false); this.error.set(''); this.load(); },
      error: e => this.error.set(errMsg(e))
    });
  }

  changeStatus(t: TaskItem, status: string) {
    this.api.setTaskStatus(t.id, status as TaskState).subscribe({
      next: () => { this.error.set(''); this.load(); },
      error: e => this.error.set(errMsg(e))
    });
  }

  remove(t: TaskItem) {
    if (!confirm(`Delete task "${t.title}"?`)) return;
    this.api.deleteTask(t.id).subscribe({ next: () => this.load(), error: e => this.error.set(errMsg(e)) });
  }
}
