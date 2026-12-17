using System.Text;
using EmsApi.Dtos;
using EmsApi.Models;
using EmsApi.Repositories;

namespace EmsApi.Services;

public interface IReportService
{
    Task<List<PerformanceDto>> GetPerformanceAsync();
    Task<byte[]> ExportPerformanceCsvAsync();
}

public class ReportService : IReportService
{
    private readonly IRepository<Employee> _employees;
    public ReportService(IRepository<Employee> employees) => _employees = employees;

    public async Task<List<PerformanceDto>> GetPerformanceAsync()
    {
        var employees = await _employees.FindAsync(e => e.IsActive, e => e.Tasks);
        var now = DateTime.UtcNow;
        return employees.Select(e =>
        {
            var total = e.Tasks.Count;
            var done = e.Tasks.Count(t => t.Status == TaskState.Done);
            var overdue = e.Tasks.Count(t => t.Status != TaskState.Done && t.DueDate < now);
            var rate = total == 0 ? 0 : Math.Round(done * 100.0 / total, 1);
            return new PerformanceDto(e.Id, $"{e.FirstName} {e.LastName}", e.Department, total, done, overdue, rate);
        }).OrderByDescending(p => p.CompletionRate).ThenBy(p => p.EmployeeName).ToList();
    }

    public async Task<byte[]> ExportPerformanceCsvAsync()
    {
        var rows = await GetPerformanceAsync();
        var sb = new StringBuilder("Employee,Department,TotalTasks,CompletedTasks,OverdueTasks,CompletionRatePercent\n");
        foreach (var r in rows)
            sb.AppendLine($"{Csv(r.EmployeeName)},{Csv(r.Department)},{r.TotalTasks},{r.CompletedTasks},{r.OverdueTasks},{r.CompletionRate}");
        return Encoding.UTF8.GetBytes(sb.ToString());
    }

    // Escapes quotes and neutralises spreadsheet formula injection.
    private static string Csv(string value)
    {
        if (value.Length > 0 && "=+-@".Contains(value[0])) value = "'" + value;
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }
}
