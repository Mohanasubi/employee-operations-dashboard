using EmployeeDetailsProject.DTOs;
using EmployeeDetailsProject.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace EmployeeDetailsProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
       private readonly IEmployeeService _employeeService;
        private readonly IDepartmentSevice _departmentService;
        public EmployeeController(IEmployeeService employeeService,IDepartmentSevice departmentService)
         {
              _employeeService = employeeService;
             _departmentService = departmentService;
        }
      
        [HttpPost("GetEmployees")]
        public async Task<IActionResult> GetEmployeesPost([FromBody] EmployeeFilterRequest? filter, [FromQuery] PageOrder? pageOrder)
        {
            var employees = await _employeeService.GetEmployees(filter,pageOrder);
            return Ok(employees);
        }

        [HttpGet("GetDepartments")]
        public async Task<IActionResult> GetAllDepartments()
        {
            var departmentsc= await _departmentService.GetAllDepartments();
            return Ok(departmentsc);
        }
      

       

    }
}
