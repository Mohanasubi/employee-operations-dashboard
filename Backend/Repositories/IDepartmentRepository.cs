namespace EmployeeDetailsProject.Repositories
{
    public interface IDepartmentRepository
    {
        Task<List<string>> GetDepartmentsAsync();
    }
}
