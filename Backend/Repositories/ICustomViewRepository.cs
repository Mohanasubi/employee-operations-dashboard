using EmployeeDetailsProject.Models;

namespace EmployeeDetailsProject.Repositories
{
    public interface ICustomViewRepository
    {
        Task SaveViewAsync(CustomView view);
         Task<List<CustomView>> GetViewsByUserAsync(string userName);
    }
}
