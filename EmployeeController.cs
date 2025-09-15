using APIFirstProject.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIFirstProject
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<ActionResult<Employee>> AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            var employees = await _context.Employees.ToListAsync();
            return Ok(employees);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployees(int id)
        {
            var employees = await _context.Employees.FindAsync(id);
            return Ok(employees);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<Employee>> DeleteEmployee(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            _context.Employees.Remove(emp);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        [HttpPut]
        public async Task<ActionResult<Employee>> UpdateEmployee(int id,Employee employee)
        {
            var emp = await _context.Employees.FindAsync(id);
            _context.Employees.Update(emp);
            emp.Name = employee.Name;
            emp.PhoneNumber = emp.PhoneNumber;
            emp.Email = emp.Email;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
