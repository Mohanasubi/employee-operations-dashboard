using EmployeeDetailsProject.DTOs;
using EmployeeDetailsProject.Models;
using EmployeeDetailsProject.Repositories;

namespace EmployeeDetailsProject.Services
{
    public class CustomViewService : ICustomViewService
    {
        private readonly ICustomViewRepository _customViewRepository;

        public CustomViewService(ICustomViewRepository customViewRepository)
        {
            _customViewRepository = customViewRepository;
        }

        public async Task SaveViewAsync(CustomViewRequest request)
        {
            var view = new CustomView
            {
                UserName = request.UserName,
                ViewName = request.ViewName,
                ViewJson = request.ViewJson,
                Active = true
            };

            await _customViewRepository.SaveViewAsync(view);
        }

        public async Task<List<CustomViewDto>> GetViewsAsync(string userName)
        {
            var data = await _customViewRepository.GetViewsByUserAsync(userName);
            return data.Select(V => new CustomViewDto
            {
                Id = V.Id,
                ViewName = V.ViewName,
                ViewJson = V.ViewJson
            }).ToList();
        }
    }
}
