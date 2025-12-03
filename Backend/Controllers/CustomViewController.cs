using EmployeeDetailsProject.DTOs;
using EmployeeDetailsProject.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeDetailsProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomViewController : ControllerBase
    {
        private readonly ICustomViewService _service;

        public CustomViewController(ICustomViewService service)
        {
            _service = service;
        }

        [HttpPost("SaveCustomView")]
        public async Task<IActionResult> SaveView([FromBody] CustomViewRequest request)
        {
            await _service.SaveViewAsync(request);
            return Ok(new { Message = "View saved successfully" });
        }

        [HttpGet("get-custom-views")]
        public async Task<IActionResult> GetViews([FromQuery] string userName)
        {
            var views = await _service.GetViewsAsync(userName);
            return Ok(views);

        }
    }
}
