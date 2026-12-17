using EmsApi.Dtos;
using FluentValidation;

namespace EmsApi.Validators;

public class LoginDtoValidator : AbstractValidator<LoginDto>
{
    public LoginDtoValidator()
    {
        RuleFor(x => x.Username).NotEmpty();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(50);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.Role).IsInEnum();
    }
}

public class EmployeeSaveDtoValidator : AbstractValidator<EmployeeSaveDto>
{
    public EmployeeSaveDtoValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(100);
        RuleFor(x => x.Department).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Position).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Salary).GreaterThan(0);
        RuleFor(x => x.HireDate).Must(d => d.Date <= DateTime.UtcNow.Date.AddDays(1))
            .WithMessage("Hire date cannot be in the future.");
    }
}

public class ProjectSaveDtoValidator : AbstractValidator<ProjectSaveDto>
{
    public ProjectSaveDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(500);
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate)
            .When(x => x.EndDate.HasValue).WithMessage("End date must be on or after the start date.");
    }
}

public class TaskSaveDtoValidator : AbstractValidator<TaskSaveDto>
{
    public TaskSaveDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.ProjectId).GreaterThan(0);
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.Priority).IsInEnum();
    }
}
