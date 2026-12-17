using EmsApi.Dtos;
using EmsApi.Exceptions;
using EmsApi.Models;
using EmsApi.Repositories;

namespace EmsApi.Services;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync(string? search, string? department);
    Task<EmployeeDto> GetByIdAsync(int id);
    Task<EmployeeDto> CreateAsync(EmployeeSaveDto dto);
    Task<EmployeeDto> UpdateAsync(int id, EmployeeSaveDto dto);
    Task DeleteAsync(int id);
}

public class EmployeeService : IEmployeeService
{
    private readonly IRepository<Employee> _repo;
    private readonly ILogger<EmployeeService> _log;

    public EmployeeService(IRepository<Employee> repo, ILogger<EmployeeService> log)
    {
        _repo = repo;
        _log = log;
    }

    public async Task<List<EmployeeDto>> GetAllAsync(string? search, string? department)
    {
        var s = string.IsNullOrWhiteSpace(search) ? null : search.Trim().ToLower();
        var d = string.IsNullOrWhiteSpace(department) ? null : department.Trim().ToLower();
        var list = await _repo.FindAsync(e =>
            (s == null || e.FirstName.ToLower().Contains(s) || e.LastName.ToLower().Contains(s) || e.Email.ToLower().Contains(s))
            && (d == null || e.Department.ToLower() == d));
        return list.OrderBy(e => e.FirstName).Select(Map).ToList();
    }

    public async Task<EmployeeDto> GetByIdAsync(int id) => Map(await GetOrThrow(id));

    public async Task<EmployeeDto> CreateAsync(EmployeeSaveDto dto)
    {
        await EnsureEmailUnique(dto.Email, null);
        var entity = new Employee();
        Apply(entity, dto);
        await _repo.AddAsync(entity);
        await _repo.SaveAsync();
        _log.LogInformation("Employee {EmployeeId} created", entity.Id);
        return Map(entity);
    }

    public async Task<EmployeeDto> UpdateAsync(int id, EmployeeSaveDto dto)
    {
        var entity = await GetOrThrow(id);
        await EnsureEmailUnique(dto.Email, id);
        if (dto.Version.HasValue) _repo.SetOriginalVersion(entity, dto.Version.Value);
        Apply(entity, dto);
        await _repo.SaveAsync();
        _log.LogInformation("Employee {EmployeeId} updated", id);
        return Map(entity);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetOrThrow(id);
        _repo.Remove(entity);
        await _repo.SaveAsync();
        _log.LogInformation("Employee {EmployeeId} deleted", id);
    }

    private async Task<Employee> GetOrThrow(int id) =>
        await _repo.GetByIdAsync(id) ?? throw new NotFoundException($"Employee {id} was not found.");

    private async Task EnsureEmailUnique(string email, int? ignoreId)
    {
        var e = email.Trim().ToLower();
        var existing = await _repo.FindAsync(x => x.Email.ToLower() == e);
        if (existing.Any(x => x.Id != ignoreId))
            throw new ConflictException("An employee with this email already exists.");
    }

    private static void Apply(Employee e, EmployeeSaveDto d)
    {
        e.FirstName = d.FirstName.Trim();
        e.LastName = d.LastName.Trim();
        e.Email = d.Email.Trim();
        e.Department = d.Department.Trim();
        e.Position = d.Position.Trim();
        e.Salary = d.Salary;
        e.HireDate = d.HireDate;
        e.IsActive = d.IsActive;
    }

    public static EmployeeDto Map(Employee e) => new(e.Id, e.FirstName, e.LastName, e.Email,
        e.Department, e.Position, e.Salary, e.HireDate, e.IsActive, e.Version);
}
