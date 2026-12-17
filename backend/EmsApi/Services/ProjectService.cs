using EmsApi.Dtos;
using EmsApi.Exceptions;
using EmsApi.Models;
using EmsApi.Repositories;

namespace EmsApi.Services;

public interface IProjectService
{
    Task<List<ProjectDto>> GetAllAsync();
    Task<ProjectDto> GetByIdAsync(int id);
    Task<ProjectDto> CreateAsync(ProjectSaveDto dto);
    Task<ProjectDto> UpdateAsync(int id, ProjectSaveDto dto);
    Task DeleteAsync(int id);
    Task<ProjectDto> AssignEmployeeAsync(int projectId, int employeeId);
    Task<ProjectDto> UnassignEmployeeAsync(int projectId, int employeeId);
}

public class ProjectService : IProjectService
{
    private readonly IRepository<Project> _projects;
    private readonly IRepository<Employee> _employees;
    private readonly ILogger<ProjectService> _log;

    public ProjectService(IRepository<Project> projects, IRepository<Employee> employees, ILogger<ProjectService> log)
    {
        _projects = projects;
        _employees = employees;
        _log = log;
    }

    public async Task<List<ProjectDto>> GetAllAsync() =>
        (await _projects.FindAsync(null, p => p.Employees, p => p.Tasks)).OrderBy(p => p.Name).Select(Map).ToList();

    public async Task<ProjectDto> GetByIdAsync(int id) => Map(await GetOrThrow(id));

    public async Task<ProjectDto> CreateAsync(ProjectSaveDto dto)
    {
        var p = new Project();
        Apply(p, dto);
        await _projects.AddAsync(p);
        await _projects.SaveAsync();
        _log.LogInformation("Project {ProjectId} created", p.Id);
        return Map(p);
    }

    public async Task<ProjectDto> UpdateAsync(int id, ProjectSaveDto dto)
    {
        var p = await GetOrThrow(id);
        if (dto.Version.HasValue) _projects.SetOriginalVersion(p, dto.Version.Value);
        Apply(p, dto);
        await _projects.SaveAsync();
        _log.LogInformation("Project {ProjectId} updated", id);
        return Map(p);
    }

    public async Task DeleteAsync(int id)
    {
        var p = await GetOrThrow(id);
        _projects.Remove(p);
        await _projects.SaveAsync();
        _log.LogInformation("Project {ProjectId} deleted", id);
    }

    public async Task<ProjectDto> AssignEmployeeAsync(int projectId, int employeeId)
    {
        var p = await GetOrThrow(projectId);
        var e = await _employees.GetByIdAsync(employeeId) ?? throw new NotFoundException($"Employee {employeeId} was not found.");
        if (p.Employees.Any(x => x.Id == employeeId))
            throw new ConflictException("Employee is already assigned to this project.");
        p.Employees.Add(e);
        await _projects.SaveAsync();
        _log.LogInformation("Employee {EmployeeId} assigned to project {ProjectId}", employeeId, projectId);
        return Map(p);
    }

    public async Task<ProjectDto> UnassignEmployeeAsync(int projectId, int employeeId)
    {
        var p = await GetOrThrow(projectId);
        var e = p.Employees.FirstOrDefault(x => x.Id == employeeId)
                ?? throw new NotFoundException("Employee is not assigned to this project.");
        p.Employees.Remove(e);
        await _projects.SaveAsync();
        return Map(p);
    }

    private async Task<Project> GetOrThrow(int id) =>
        await _projects.GetByIdAsync(id, p => p.Employees, p => p.Tasks)
        ?? throw new NotFoundException($"Project {id} was not found.");

    private static void Apply(Project p, ProjectSaveDto d)
    {
        p.Name = d.Name.Trim();
        p.Description = d.Description?.Trim() ?? "";
        p.StartDate = d.StartDate;
        p.EndDate = d.EndDate;
        p.Status = d.Status;
    }

    public static ProjectDto Map(Project p) => new(p.Id, p.Name, p.Description, p.StartDate, p.EndDate, p.Status,
        p.Version, p.Employees.Select(e => new EmployeeSummaryDto(e.Id, $"{e.FirstName} {e.LastName}")).ToList(), p.Tasks.Count);
}
