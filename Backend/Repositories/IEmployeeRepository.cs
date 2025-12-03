using EmployeeDetailsProject.DTOs;
using EmployeeDetailsProject.Models;

namespace EmployeeDetailsProject.Repositories
{
    public interface IEmployeeRepository
    {
        Task<PaginatedResponse<Employee>> GetAllAsync(EmployeeFilterRequest? filter = null, PageOrder? pageOrder = null);
    }
}
