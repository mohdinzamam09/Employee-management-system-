import { Component, OnInit, inject, signal } from '@angular/core';
import { ApiService } from '../core/api.service';
import { errMsg } from '../core/auth.interceptor';
import { Performance } from '../models';

@Component({
  selector: 'app-performance',
  standalone: true,
  template: `
    <div class="card">
      <h2>Employee Performance</h2>
      @if (error()) { <div class="error">{{ error() }}</div> }
      <div class="toolbar"><button (click)="export()">Export CSV</button></div>
      <table>
        <thead><tr><th>Employee</th><th>Department</th><th>Total</th><th>Completed</th><th>Overdue</th><th>Completion</th></tr></thead>
        <tbody>
          @for (r of rows(); track r.employeeId) {
            <tr>
              <td>{{ r.employeeName }}</td><td>{{ r.department }}</td>
              <td>{{ r.totalTasks }}</td><td>{{ r.completedTasks }}</td><td>{{ r.overdueTasks }}</td>
              <td style="min-width:160px">
                <div style="background:#e5e7eb;border-radius:4px;height:10px">
                  <div [style.width.%]="r.completionRate" style="background:#16a34a;height:10px;border-radius:4px"></div>
                </div>
                {{ r.completionRate }}%
              </td>
            </tr>
          } @empty {
            <tr><td colspan="6" class="muted">No data.</td></tr>
          }
        </tbody>
      </table>
    </div>
  `
})
export class PerformanceComponent implements OnInit {
  private api = inject(ApiService);
  rows = signal<Performance[]>([]);
  error = signal('');

  ngOnInit() {
    this.api.getPerformance().subscribe({ next: d => this.rows.set(d), error: e => this.error.set(errMsg(e)) });
  }

  export() {
    this.api.exportPerformance().subscribe({
      next: blob => {
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = 'employee-performance.csv';
        a.click();
        URL.revokeObjectURL(url);
      },
      error: e => this.error.set(errMsg(e))
    });
  }
}
