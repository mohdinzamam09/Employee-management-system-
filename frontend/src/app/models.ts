export type Role = 'Admin' | 'Manager' | 'Employee';
export type ProjectStatus = 'Planned' | 'Active' | 'Completed';
export type TaskState = 'Todo' | 'InProgress' | 'Done';
export type TaskPriority = 'Low' | 'Medium' | 'High';

export interface LoginResponse { token: string; username: string; role: Role; expiresAt: string; }

export interface Employee {
  id: number; firstName: string; lastName: string; email: string; department: string;
  position: string; salary: number; hireDate: string; isActive: boolean; version: string;
}
export type EmployeeSave = Omit<Employee, 'id' | 'version'> & { version?: string };

export interface EmployeeSummary { id: number; fullName: string; }

export interface Project {
  id: number; name: string; description: string; startDate: string; endDate?: string | null;
  status: ProjectStatus; version: string; employees: EmployeeSummary[]; taskCount: number;
}
export interface ProjectSave {
  name: string; description: string; startDate: string; endDate: string | null;
  status: ProjectStatus; version?: string;
}

export interface TaskItem {
  id: number; title: string; description: string; status: TaskState; priority: TaskPriority;
  dueDate?: string | null; completedAt?: string | null; projectId: number; projectName: string;
  employeeId?: number | null; employeeName?: string | null; version: string;
}
export interface TaskSave {
  title: string; description: string; status: TaskState; priority: TaskPriority;
  dueDate: string | null; projectId: number; employeeId: number | null; version?: string;
}

export interface Performance {
  employeeId: number; employeeName: string; department: string; totalTasks: number;
  completedTasks: number; overdueTasks: number; completionRate: number;
}
