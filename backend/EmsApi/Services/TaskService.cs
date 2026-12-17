using EmsApi.Dtos;
using EmsApi.Exceptions;
using EmsApi.Models;
using EmsApi.Repositories;

namespace EmsApi.Services;

public interface ITaskService
{
    Task<List<TaskDto>> GetAllAsync(int? projectId, int? employeeId, TaskState? status);
    Task<TaskDto> GetByIdAsync(int id);
    Task<TaskDto> CreateAsync(TaskSaveDto dto);
    Task<TaskDto> UpdateAsync(int id, TaskSaveDto dto);
    Task<TaskDto> UpdateStatusAsync(int id, TaskState status);
    Task DeleteAsync(int id);
}

public class TaskService : ITaskService
{
    private readonly IRepository<TaskItem> _tasks;
    private readonly IRepository<Project> _projects;
    private readonly IRepository<Employee> _employees;
    private readonly ILogger<TaskService> _log;

    public TaskService(IRepository<TaskItem> tasks, IRepository<Project> projects,
        IRepository<Employee> employees, ILogger<TaskService> log)
    {
        _tasks = tasks;
        _projects = projects;
        _employees = employees;
        _log = log;
    }

    public async Task<List<TaskDto>> GetAllAsync(int? projectId, int? employeeId, TaskState? status)
    {
        var list = await _tasks.FindAsync(t =>
            (projectId == null || t.ProjectId == projectId) &&
            (employeeId == null || t.EmployeeId == employeeId) &&
            (status == null || t.Status == status), t => t.Project, t => t.Employee);
        return list.OrderBy(t => t.Status).ThenBy(t => t.DueDate).Select(Map).ToList();
    }

    public async Task<TaskDto> GetByIdAsync(int id) => Map(await GetOrThrow(id));

    public async Task<TaskDto> CreateAsync(TaskSaveDto dto)
    {
        await ValidateReferences(dto);
        var t = new TaskItem();
        Apply(t, dto);
        await _tasks.AddAsync(t);
        await _tasks.SaveAsync();
        _log.LogInformation("Task {TaskId} created", t.Id);
        return await GetByIdAsync(t.Id);
    }

    public async Task<TaskDto> UpdateAsync(int id, TaskSaveDto dto)
    {
        var t = await GetOrThrow(id);
        await ValidateReferences(dto);
        if (dto.Version.HasValue) _tasks.SetOriginalVersion(t, dto.Version.Value);
        Apply(t, dto);
        await _tasks.SaveAsync();
        _log.LogInformation("Task {TaskId} updated", id);
        return await GetByIdAsync(id);
    }

    public async Task<TaskDto> UpdateStatusAsync(int id, TaskState status)
    {
        var t = await GetOrThrow(id);
        SetStatus(t, status);
        await _tasks.SaveAsync();
        _log.LogInformation("Task {TaskId} status changed to {Status}", id, status);
        return Map(t);
    }

    public async Task DeleteAsync(int id)
    {
        var t = await GetOrThrow(id);
        _tasks.Remove(t);
        await _tasks.SaveAsync();
        _log.LogInformation("Task {TaskId} deleted", id);
    }

    private async Task<TaskItem> GetOrThrow(int id) =>
        await _tasks.GetByIdAsync(id, t => t.Project, t => t.Employee)
        ?? throw new NotFoundException($"Task {id} was not found.");

    private async Task ValidateReferences(TaskSaveDto dto)
    {
        if (await _projects.GetByIdAsync(dto.ProjectId) == null)
            throw new NotFoundException($"Project {dto.ProjectId} was not found.");
        if (dto.EmployeeId.HasValue && await _employees.GetByIdAsync(dto.EmployeeId.Value) == null)
            throw new NotFoundException($"Employee {dto.EmployeeId} was not found.");
    }

    private static void Apply(TaskItem t, TaskSaveDto d)
    {
        t.Title = d.Title.Trim();
        t.Description = d.Description?.Trim() ?? "";
        t.Priority = d.Priority;
        t.DueDate = d.DueDate;
        t.ProjectId = d.ProjectId;
        t.EmployeeId = d.EmployeeId;
        SetStatus(t, d.Status);
    }

    private static void SetStatus(TaskItem t, TaskState s)
    {
        t.Status = s;
        t.CompletedAt = s == TaskState.Done ? (t.CompletedAt ?? DateTime.UtcNow) : null;
    }

    public static TaskDto Map(TaskItem t) => new(t.Id, t.Title, t.Description, t.Status, t.Priority, t.DueDate,
        t.CompletedAt, t.ProjectId, t.Project?.Name ?? "", t.EmployeeId,
        t.Employee == null ? null : $"{t.Employee.FirstName} {t.Employee.LastName}", t.Version);
}
