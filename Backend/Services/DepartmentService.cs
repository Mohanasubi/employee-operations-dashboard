using EmployeeDetailsProject.Repositories;
using System.Threading.Tasks;

namespace EmployeeDetailsProject.Services
{
    public class DepartmentService : IDepartmentSevice
    {
        private readonly IDepartmentRepository _departmentRepository;
        public DepartmentService(IDepartmentRepository departmentrepo)
        {
             _departmentRepository = departmentrepo;
        }
        public async Task<List<string>> GetAllDepartments()
        {
            return await _departmentRepository.GetDepartmentsAsync();
        }
    }
}
