using Microsoft.AspNetCore.Mvc;
using HRMSApp.Data;
using HRMSApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HRMSApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GoalsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public GoalsController(ApplicationDbContext context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Goal>>> GetGoals()
        => await _context.Goals.ToListAsync();

    [HttpPost]
    public async Task<ActionResult<Goal>> AddGoal(Goal goal)
    {
        _context.Goals.Add(goal);
        await _context.SaveChangesAsync();
        return goal;
    }
}
