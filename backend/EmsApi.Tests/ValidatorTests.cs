using EmsApi.Dtos;
using EmsApi.Models;
using EmsApi.Validators;

namespace EmsApi.Tests;

public class ValidatorTests
{
    private static EmployeeSaveDto Valid() =>
        new("Ann", "Lee", "ann@x.com", "IT", "Dev", 1000m, new DateTime(2022, 1, 1), true, null);

    [Fact]
    public void Employee_Valid_Passes() =>
        Assert.True(new EmployeeSaveDtoValidator().Validate(Valid()).IsValid);

    [Theory]
    [InlineData("", "Lee", "ann@x.com", 1000)]
    [InlineData("Ann", "Lee", "not-an-email", 1000)]
    [InlineData("Ann", "Lee", "ann@x.com", 0)]
    public void Employee_Invalid_Fails(string first, string last, string email, int salary) =>
        Assert.False(new EmployeeSaveDtoValidator().Validate(Valid() with { FirstName = first, LastName = last, Email = email, Salary = salary }).IsValid);

    [Fact]
    public void Employee_FutureHireDate_Fails() =>
        Assert.False(new EmployeeSaveDtoValidator().Validate(Valid() with { HireDate = DateTime.UtcNow.AddYears(1) }).IsValid);

    [Fact]
    public void Project_EndBeforeStart_Fails()
    {
        var dto = new ProjectSaveDto("P", null, new DateTime(2024, 5, 1), new DateTime(2024, 4, 1), ProjectStatus.Active, null);
        Assert.False(new ProjectSaveDtoValidator().Validate(dto).IsValid);
    }

    [Fact]
    public void Task_EmptyTitle_Fails()
    {
        var dto = new TaskSaveDto("", null, TaskState.Todo, TaskPriority.Low, null, 1, null, null);
        Assert.False(new TaskSaveDtoValidator().Validate(dto).IsValid);
    }

    [Fact]
    public void Register_ShortPassword_Fails() =>
        Assert.False(new RegisterDtoValidator().Validate(new RegisterDto("bob", "short", UserRole.Employee)).IsValid);
}
