using EmsApi.Models;

namespace EmsApi.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Users.Any())
        {
            db.Users.AddRange(
                new AppUser { Username = "admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"), Role = UserRole.Admin },
                new AppUser { Username = "manager", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Manager@123"), Role = UserRole.Manager },
                new AppUser { Username = "employee", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Employee@123"), Role = UserRole.Employee });
        }

        if (!db.Employees.Any())
        {
            var emps = new[]
            {
                new Employee { FirstName = "Asha", LastName = "Verma", Email = "asha.verma@example.com", Department = "Engineering", Position = "Developer", Salary = 60000, HireDate = new DateTime(2022, 3, 14) },
                new Employee { FirstName = "Rohan", LastName = "Singh", Email = "rohan.singh@example.com", Department = "Engineering", Position = "Tech Lead", Salary = 90000, HireDate = new DateTime(2020, 7, 1) },
                new Employee { FirstName = "Meera", LastName = "Iyer", Email = "meera.iyer@example.com", Department = "QA", Position = "Tester", Salary = 50000, HireDate = new DateTime(2023, 1, 9) },
                new Employee { FirstName = "Kabir", LastName = "Khan", Email = "kabir.khan@example.com", Department = "HR", Position = "HR Executive", Salary = 45000, HireDate = new DateTime(2021, 11, 22) },
                new Employee { FirstName = "Neha", LastName = "Gupta", Email = "neha.gupta@example.com", Department = "Engineering", Position = "Developer", Salary = 62000, HireDate = new DateTime(2024, 2, 5) }
            };
            db.Employees.AddRange(emps);

            var p1 = new Project { Name = "Payroll Portal", Description = "Web portal for payroll processing.", StartDate = DateTime.Today.AddDays(-60), Status = ProjectStatus.Active, Employees = { emps[0], emps[1], emps[2] } };
            var p2 = new Project { Name = "HR Chatbot", Description = "Chatbot answering HR policy questions.", StartDate = DateTime.Today.AddDays(-10), Status = ProjectStatus.Planned, Employees = { emps[3], emps[4] } };
            db.Projects.AddRange(p1, p2);

            db.Tasks.AddRange(
                new TaskItem { Title = "Design database schema", Status = TaskState.Done, Priority = TaskPriority.High, DueDate = DateTime.Today.AddDays(-30), CompletedAt = DateTime.UtcNow.AddDays(-32), Project = p1, Employee = emps[0] },
                new TaskItem { Title = "Build login API", Status = TaskState.Done, Priority = TaskPriority.High, DueDate = DateTime.Today.AddDays(-20), CompletedAt = DateTime.UtcNow.AddDays(-21), Project = p1, Employee = emps[1] },
                new TaskItem { Title = "Payslip generation", Status = TaskState.InProgress, Priority = TaskPriority.Medium, DueDate = DateTime.Today.AddDays(5), Project = p1, Employee = emps[0] },
                new TaskItem { Title = "Write test cases", Status = TaskState.Todo, Priority = TaskPriority.Medium, DueDate = DateTime.Today.AddDays(-2), Project = p1, Employee = emps[2] },
                new TaskItem { Title = "Collect HR policies", Status = TaskState.InProgress, Priority = TaskPriority.Low, DueDate = DateTime.Today.AddDays(10), Project = p2, Employee = emps[3] },
                new TaskItem { Title = "Chatbot prototype", Status = TaskState.Todo, Priority = TaskPriority.High, DueDate = DateTime.Today.AddDays(20), Project = p2, Employee = emps[4] });
        }

        db.SaveChanges();
    }
}
