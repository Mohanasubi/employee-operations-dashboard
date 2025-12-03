using EmployeeDetailsProject.DTOs;
using EmployeeDetailsProject.Models;

namespace EmployeeDetailsProject.Services
{
    public interface IEmployeeService
    {
        Task<PaginatedResponse<Employee>> GetEmployees(EmployeeFilterRequest? filter, PageOrder? pageOrder);
    }
}
