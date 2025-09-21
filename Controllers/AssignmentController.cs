using Microsoft.AspNetCore.Mvc;
using HRMSApp.Data;
using HRMSApp.Models;
using HRMSApp.Models.DTOs;   
using Microsoft.EntityFrameworkCore;

namespace HRMSApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssignmentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AssignmentsController(ApplicationDbContext context) => _context = context;

    [HttpPost]
    public async Task<IActionResult> AssignGoal(int employeeId, int goalId)
    {
        var assignment = new EmployeeGoal { EmployeeId = employeeId, GoalId = goalId };
        _context.EmployeeGoals.Add(assignment);
        await _context.SaveChangesAsync();
        return Ok("Goal assigned successfully");
    }

   [HttpGet("{employeeId}")]
public async Task<ActionResult> GetEmployeeGoals(int employeeId)
{
    var data = await _context.EmployeeGoals
        .Where(eg => eg.EmployeeId == employeeId)
        .Include(eg => eg.Goal)
        .Select(eg => new 
        {
            GoalId = eg.GoalId,
            GoalTitle = eg.Goal.Title
        })
        .ToListAsync();

    return Ok(data);
}

       [HttpGet("report")]
    public async Task<IActionResult> GetAssignmentsReport()
    {
        var report = await _context.EmployeeGoals
            .Include(eg => eg.Employee)
            .Include(eg => eg.Goal)
            .Select(eg => new AssignmentReportDto
            {
                EmployeeName = eg.Employee.Name,
                GoalTitle = eg.Goal.Title
            })
            .ToListAsync();

        return Ok(report);
    }

    [HttpGet("report/grouped")]
    public async Task<IActionResult> GetGroupedReport()
    {
        var report = await _context.Goals
            .Include(g => g.EmployeeGoals)
            .ThenInclude(eg => eg.Employee)
            .Select(g => new GoalReportDto
            {
                GoalTitle = g.Title,
                Employees = g.EmployeeGoals
                    .Select(eg => eg.Employee.Name)
                    .ToList()
            })
            .ToListAsync();

        return Ok(report);
    }
}
