using EmployeeDetailsProject.ContextClasses;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDetailsProject.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _context;
        public DepartmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<string>> GetDepartmentsAsync()
        {
            return await _context.Employees
                                 .Select(e => e.Department)
                                 .Distinct()
                                 .ToListAsync();
        }
    }
}
