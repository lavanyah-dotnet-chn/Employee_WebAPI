using EmployeeApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EmployeeApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private static readonly List<Employee> _employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Lavanyah B", Department = "HR", MobileNo = "7358842469", Email = "lavanyah@encora.com" },
            new Employee { Id = 2, Name = "Jenin", Department = "IT", MobileNo = "7358863691", Email = "jen@yahoo.com" }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Employee>> GetAllEmployees()
            => Ok(_employees);

        [HttpGet("{id}")]
        public ActionResult<Employee> GetEmployeeById([FromRoute] int id)
        {
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();
            return Ok(emp);
        }

        [HttpGet("by-department")]
        public ActionResult<IEnumerable<Employee>> GetEmployeesByDept([FromQuery] string dept)
        {
            if (string.IsNullOrWhiteSpace(dept)) return BadRequest("Please provide ?dept=...");
            var results = _employees.Where(e => e.Department.Equals(dept, System.StringComparison.OrdinalIgnoreCase));
            return Ok(results);
        }

        [HttpPost]
        public ActionResult<Employee> AddEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            if (_employees.Any(e => e.Id == employee.Id)) return Conflict("Employee with this Id already exists.");

            _employees.Add(employee);
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateEmployee([FromRoute] int id, [FromBody] Employee updated)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var existing = _employees.FirstOrDefault(e => e.Id == id);
            if (existing == null) return NotFound();

            existing.Name = updated.Name;
            existing.Department = updated.Department;
            existing.MobileNo = updated.MobileNo;
            existing.Email = updated.Email;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee([FromRoute] int id)
        {
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();
            _employees.Remove(emp);
            return NoContent();
        }

        [HttpPatch("{id}/email")]
        public IActionResult UpdateEmployeeEmail([FromRoute] int id, [FromBody] EmailUpdateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();
            emp.Email = dto.Email;
            return NoContent();
        }
    }
    public class EmailUpdateDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
