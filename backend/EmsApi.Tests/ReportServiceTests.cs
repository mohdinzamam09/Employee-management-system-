using System.Linq.Expressions;
using System.Text;
using EmsApi.Models;
using EmsApi.Repositories;
using EmsApi.Services;
using Moq;

namespace EmsApi.Tests;

public class ReportServiceTests
{
    private static ReportService Build(List<Employee> employees)
    {
        var repo = new Mock<IRepository<Employee>>();
        repo.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Employee, bool>>>(), It.IsAny<Expression<Func<Employee, object?>>[]>()))
            .ReturnsAsync(employees);
        return new ReportService(repo.Object);
    }

    private static Employee Emp(string first, params TaskItem[] tasks) =>
        new() { Id = 1, FirstName = first, LastName = "X", Department = "IT", Tasks = tasks.ToList() };

    [Fact]
    public async Task Performance_ComputesCompletionAndOverdue()
    {
        var emp = Emp("Ann",
            new TaskItem { Status = TaskState.Done },
            new TaskItem { Status = TaskState.Todo, DueDate = DateTime.UtcNow.AddDays(-1) },
            new TaskItem { Status = TaskState.InProgress, DueDate = DateTime.UtcNow.AddDays(3) },
            new TaskItem { Status = TaskState.Done });

        var row = (await Build(new() { emp }).GetPerformanceAsync()).Single();

        Assert.Equal(4, row.TotalTasks);
        Assert.Equal(2, row.CompletedTasks);
        Assert.Equal(1, row.OverdueTasks);
        Assert.Equal(50.0, row.CompletionRate);
    }

    [Fact]
    public async Task Performance_NoTasks_RateIsZero()
    {
        var row = (await Build(new() { Emp("Bob") }).GetPerformanceAsync()).Single();
        Assert.Equal(0, row.CompletionRate);
    }

    [Fact]
    public async Task ExportCsv_HasHeaderAndNeutralisesFormulas()
    {
        var csv = Encoding.UTF8.GetString(await Build(new() { Emp("=cmd") }).ExportPerformanceCsvAsync());
        Assert.StartsWith("Employee,Department", csv);
        Assert.Contains("\"'=cmd X\"", csv);
    }
}
