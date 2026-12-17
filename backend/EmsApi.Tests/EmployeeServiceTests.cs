using System.Linq.Expressions;
using EmsApi.Dtos;
using EmsApi.Exceptions;
using EmsApi.Models;
using EmsApi.Repositories;
using EmsApi.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EmsApi.Tests;

public class EmployeeServiceTests
{
    private readonly Mock<IRepository<Employee>> _repo = new();
    private EmployeeService Sut() => new(_repo.Object, NullLogger<EmployeeService>.Instance);

    private static EmployeeSaveDto Dto(string email = "ann@x.com") =>
        new("Ann", "Lee", email, "IT", "Dev", 5000m, new DateTime(2023, 1, 1), true, null);

    private void SetupFind(List<Employee> result) =>
        _repo.Setup(r => r.FindAsync(It.IsAny<Expression<Func<Employee, bool>>>(), It.IsAny<Expression<Func<Employee, object?>>[]>()))
             .ReturnsAsync(result);

    private void SetupGet(int id, Employee? result) =>
        _repo.Setup(r => r.GetByIdAsync(id, It.IsAny<Expression<Func<Employee, object?>>[]>())).ReturnsAsync(result);

    [Fact]
    public async Task Create_NewEmail_AddsAndSaves()
    {
        SetupFind(new List<Employee>());
        var result = await Sut().CreateAsync(Dto());
        Assert.Equal("Ann", result.FirstName);
        _repo.Verify(r => r.AddAsync(It.IsAny<Employee>()), Times.Once);
        _repo.Verify(r => r.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task Create_DuplicateEmail_ThrowsConflict()
    {
        SetupFind(new List<Employee> { new() { Id = 9, Email = "ann@x.com" } });
        await Assert.ThrowsAsync<ConflictException>(() => Sut().CreateAsync(Dto()));
        _repo.Verify(r => r.SaveAsync(), Times.Never);
    }

    [Fact]
    public async Task GetById_Missing_ThrowsNotFound()
    {
        SetupGet(5, null);
        await Assert.ThrowsAsync<NotFoundException>(() => Sut().GetByIdAsync(5));
    }

    [Fact]
    public async Task Update_AppliesChangesAndSetsOriginalVersion()
    {
        var existing = new Employee { Id = 1, FirstName = "Old", Email = "old@x.com" };
        SetupGet(1, existing);
        SetupFind(new List<Employee>());
        var version = Guid.NewGuid();

        var result = await Sut().UpdateAsync(1, Dto() with { Version = version });

        Assert.Equal("Ann", result.FirstName);
        _repo.Verify(r => r.SetOriginalVersion(existing, version), Times.Once);
        _repo.Verify(r => r.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task Delete_Existing_RemovesAndSaves()
    {
        var existing = new Employee { Id = 2 };
        SetupGet(2, existing);
        await Sut().DeleteAsync(2);
        _repo.Verify(r => r.Remove(existing), Times.Once);
        _repo.Verify(r => r.SaveAsync(), Times.Once);
    }
}
