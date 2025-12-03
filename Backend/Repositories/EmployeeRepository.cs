using EmployeeDetailsProject.ContextClasses;
using EmployeeDetailsProject.DTOs;
using EmployeeDetailsProject.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeDetailsProject.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _context;
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<PaginatedResponse<Employee>> GetAllAsync(EmployeeFilterRequest? filter = null, PageOrder? pageOrder = null)
        {
            var query = _context.Set<Employee>().AsQueryable();

            // Apply filters
            if (filter != null)
            {
                if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
                {
                    var q = filter.SearchTerm.ToLower();

                    query = query.Where(e =>
                        e.Name.ToLower().Contains(q) ||
                        e.Department.ToLower().Contains(q) ||
                        e.Id.ToString().Contains(q)
                    );
                }
                if (filter.Name != null)
                {
                    query = query.Where(e => filter.Name.Contains(e.Name));
                }

                if (filter.Department != null)
                {
                    query = query.Where(e => filter.Department.Contains(e.Department));
                }

                if (filter.Salary != null)
                {
                    if (filter.Salary.Min.HasValue)
                    {
                        query = query.Where(e => e.Salary >= filter.Salary.Min.Value);
                    }
                    if (filter.Salary.Max.HasValue)
                    {
                        query = query.Where(e => e.Salary <= filter.Salary.Max.Value);
                    }
                }

                if (filter.JoiningDate != null)
                {
                    if (filter.JoiningDate.FromDate.HasValue)
                    {
                        query = query.Where(e => e.DateOfJoining >= filter.JoiningDate.FromDate.Value);
                    }
                    if (filter.JoiningDate.ToDate.HasValue)
                    {
                        query = query.Where(e => e.DateOfJoining <= filter.JoiningDate.ToDate.Value);
                    }
                }
            }
            //sortBy
            if (pageOrder?.SortBy != null)
            {
                var sortBy = pageOrder.SortBy;
                var orderBy = pageOrder.OrderBy?.ToLower() ?? "asc";

                var property = typeof(Employee).GetProperty(sortBy);

                if (property != null)
                {
                    query = orderBy == "desc" ?
                            query.OrderByDescending(e => EF.Property<object>(e, sortBy)) :
                            query.OrderBy(e => EF.Property<object>(e, sortBy));
                }
            }

            //pagination
            var totalCount = query.Count();
            int pageNumber = pageOrder?.PageNumber ?? 1;
            int pageSize = pageOrder?.PageSize ?? 10;

            query = query.Skip((pageNumber - 1) * pageSize)
                           .Take(pageSize);
            var data = query.ToList();

            var result = new PaginatedResponse<Employee>
            {
                Items = data,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
            
            return Task.FromResult(result);
        }
    }
}
