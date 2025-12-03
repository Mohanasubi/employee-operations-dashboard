using EmployeeDetailsProject.DTOs;

namespace EmployeeDetailsProject.Services
{
    public interface ICustomViewService
    {
        Task SaveViewAsync(CustomViewRequest request);
        Task<List<CustomViewDto>> GetViewsAsync(string userName);
    }
}
