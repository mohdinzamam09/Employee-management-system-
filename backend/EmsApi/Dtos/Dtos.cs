using EmsApi.Models;

namespace EmsApi.Dtos;

public record LoginDto(string Username, string Password);
public record RegisterDto(string Username, string Password, UserRole Role);
public record LoginResponse(string Token, string Username, UserRole Role, DateTime ExpiresAt);

public record EmployeeDto(int Id, string FirstName, string LastName, string Email, string Department,
    string Position, decimal Salary, DateTime HireDate, bool IsActive, Guid Version);
public record EmployeeSaveDto(string FirstName, string LastName, string Email, string Department,
    string Position, decimal Salary, DateTime HireDate, bool IsActive, Guid? Version);
public record EmployeeSummaryDto(int Id, string FullName);

public record ProjectDto(int Id, string Name, string Description, DateTime StartDate, DateTime? EndDate,
    ProjectStatus Status, Guid Version, List<EmployeeSummaryDto> Employees, int TaskCount);
public record ProjectSaveDto(string Name, string? Description, DateTime StartDate, DateTime? EndDate,
    ProjectStatus Status, Guid? Version);

public record TaskDto(int Id, string Title, string Description, TaskState Status, TaskPriority Priority,
    DateTime? DueDate, DateTime? CompletedAt, int ProjectId, string ProjectName, int? EmployeeId,
    string? EmployeeName, Guid Version);
public record TaskSaveDto(string Title, string? Description, TaskState Status, TaskPriority Priority,
    DateTime? DueDate, int ProjectId, int? EmployeeId, Guid? Version);
public record StatusUpdateDto(TaskState Status);

public record PerformanceDto(int EmployeeId, string EmployeeName, string Department, int TotalTasks,
    int CompletedTasks, int OverdueTasks, double CompletionRate);
