using Back_EndAPI.Entities;
using Back_EndAPI.Services;
using ClassLibrary.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Back_EndAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _employeeService;

        public EmployeeController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // GET: api/employee/{id}
        // Returns a single employee with their roles and permissions
        [HttpGet("{id}")]
        public async Task<ActionResult<employeeA>> GetEmployeeWithRoles(int id)
        {
            var employee = await _employeeService.GetEmployeeWithRolesAsync(id);

            if (employee == null)
                return NotFound($"Employee with ID {id} not found");

            return Ok(employee);
        }

        // GET: api/employee
        // Returns all employees with their roles and permissions
        [HttpGet]
        public async Task<ActionResult<List<employeeA>>> GetAllEmployeesWithRoles()
        {
            var employees = await _employeeService.GetAllEmployeesWithRolesAsync();
            return Ok(employees);
        }
    }
}
