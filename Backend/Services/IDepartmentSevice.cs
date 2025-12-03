namespace EmployeeDetailsProject.Services
{
    public interface IDepartmentSevice
    {
        public  Task<List<string>> GetAllDepartments();
    }
}
