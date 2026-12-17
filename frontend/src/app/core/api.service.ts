import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { environment } from '../../environments/environment';
import {
  Employee, EmployeeSave, Performance, Project, ProjectSave, TaskItem, TaskSave, TaskState
} from '../models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private http = inject(HttpClient);
  private base = environment.apiUrl;

  // Employees
  getEmployees(search = '') {
    let params = new HttpParams();
    if (search.trim()) params = params.set('search', search.trim());
    return this.http.get<Employee[]>(`${this.base}/employees`, { params });
  }
  createEmployee(body: EmployeeSave) { return this.http.post<Employee>(`${this.base}/employees`, body); }
  updateEmployee(id: number, body: EmployeeSave) { return this.http.put<Employee>(`${this.base}/employees/${id}`, body); }
  deleteEmployee(id: number) { return this.http.delete<void>(`${this.base}/employees/${id}`); }

  // Projects
  getProjects() { return this.http.get<Project[]>(`${this.base}/projects`); }
  createProject(body: ProjectSave) { return this.http.post<Project>(`${this.base}/projects`, body); }
  updateProject(id: number, body: ProjectSave) { return this.http.put<Project>(`${this.base}/projects/${id}`, body); }
  deleteProject(id: number) { return this.http.delete<void>(`${this.base}/projects/${id}`); }
  assign(projectId: number, employeeId: number) {
    return this.http.post<Project>(`${this.base}/projects/${projectId}/employees/${employeeId}`, {});
  }
  unassign(projectId: number, employeeId: number) {
    return this.http.delete<Project>(`${this.base}/projects/${projectId}/employees/${employeeId}`);
  }

  // Tasks
  getTasks(projectId?: number | null, status?: string) {
    let params = new HttpParams();
    if (projectId) params = params.set('projectId', projectId);
    if (status) params = params.set('status', status);
    return this.http.get<TaskItem[]>(`${this.base}/tasks`, { params });
  }
  createTask(body: TaskSave) { return this.http.post<TaskItem>(`${this.base}/tasks`, body); }
  updateTask(id: number, body: TaskSave) { return this.http.put<TaskItem>(`${this.base}/tasks/${id}`, body); }
  setTaskStatus(id: number, status: TaskState) {
    return this.http.patch<TaskItem>(`${this.base}/tasks/${id}/status`, { status });
  }
  deleteTask(id: number) { return this.http.delete<void>(`${this.base}/tasks/${id}`); }

  // Reports
  getPerformance() { return this.http.get<Performance[]>(`${this.base}/reports/performance`); }
  exportPerformance() {
    return this.http.get(`${this.base}/reports/performance/export`, { responseType: 'blob' });
  }
}
