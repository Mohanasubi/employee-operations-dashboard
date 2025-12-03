using EmployeeDetailsProject.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDetailsProject.ContextClasses
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; } = default!;

        public DbSet<CustomView> CustomViews { get; set; } = default!;

        public DbSet<ProjectDetails> Projects { get; set; } = default!;

    }
}
