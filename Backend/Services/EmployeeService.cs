using EmployeeDetailsProject.DTOs;
using EmployeeDetailsProject.Models;
using EmployeeDetailsProject.Repositories;

namespace EmployeeDetailsProject.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }

        public Task<PaginatedResponse<Employee>> GetEmployees(EmployeeFilterRequest? filter, PageOrder? pageOrder)
        {
            return _repo.GetAllAsync(filter,pageOrder);
        }
    }
}
