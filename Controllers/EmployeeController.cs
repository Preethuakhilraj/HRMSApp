using HRMSApp.Data;
using HRMSApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HRMSApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employee>>> GetEmployees()
        {
            return await _context.Employees.Include(e => e.EmployeeGoals)
                                           .ThenInclude(eg => eg.Goal)
                                           .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Employee>> AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        [HttpPost("{employeeId}/assign-goal/{goalId}")]
        public async Task<IActionResult> AssignGoal(int employeeId, int goalId)
        {
            var emp = await _context.Employees.FindAsync(employeeId);
            var goal = await _context.Goals.FindAsync(goalId);

            if (emp == null || goal == null)
                return NotFound();

            _context.EmployeeGoals.Add(new EmployeeGoal { EmployeeId = employeeId, GoalId = goalId });
            await _context.SaveChangesAsync();

            return Ok("Goal Assigned!");
        }
    }
}
