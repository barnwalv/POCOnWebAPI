using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using POCOnWebAPI.Data;
using POCOnWebAPI.Models;

namespace POCOnWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public EmployeesController(EmployeeDbContext context)
        {
            _context = context;
        }
        // api/Employees/GetEmployees
        [HttpGet("GetEmployeesFromHardCode")]
        public async Task<IActionResult> GetEmployeesFalanaDhikana()
        {
            var employees = new[]
            {
                new { Id = 1, Name = "John Doe", Position = "Software Engineer" },
                new { Id = 2, Name = "Jane Smith", Position = "Project Manager" },
                new { Id = 3, Name = "Sam Brown", Position = "QA Analyst" }
            };
            return Ok(employees);
        }

        // api/Employees/AddEmployee
        [HttpPost("AddEmployee")]
        public async Task<IActionResult> AddEmployeeFalanaDhikana([FromBody] Employees employee)
        {
            if (employee == null) 
            {
                return BadRequest("Employee data is null");
            }
            // add to db
            await _context.Employees.AddAsync(employee);
            await  _context.SaveChangesAsync();
            // with message data saved successfully

            return Ok($"Employee added successfully with ID: {employee.EmployeesId}");

        }
    }
}
