namespace EmsApi.Models;

public interface IVersioned { Guid Version { get; set; } }

public enum UserRole { Admin, Manager, Employee }
public enum ProjectStatus { Planned, Active, Completed }
public enum TaskState { Todo, InProgress, Done }
public enum TaskPriority { Low, Medium, High }

public class Employee : IVersioned
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Department { get; set; } = "";
    public string Position { get; set; } = "";
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid Version { get; set; } = Guid.NewGuid();
    public List<Project> Projects { get; set; } = new();
    public List<TaskItem> Tasks { get; set; } = new();
}

public class Project : IVersioned
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Planned;
    public Guid Version { get; set; } = Guid.NewGuid();
    public List<Employee> Employees { get; set; } = new();
    public List<TaskItem> Tasks { get; set; } = new();
}

public class TaskItem : IVersioned
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public TaskState Status { get; set; } = TaskState.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    public int? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public Guid Version { get; set; } = Guid.NewGuid();
}

public class AppUser
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Employee;
}
