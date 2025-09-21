using Microsoft.EntityFrameworkCore;
using HRMSApp.Data;
using HRMSApp.Models.DTOs;

namespace HRMSApp.Services
{
    public class ReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

            public async Task<List<AssignmentReportDto>> GetAssignmentsReportAsync()
        {
            return await _context.EmployeeGoals   
                .Include(eg => eg.Employee)
                .Include(eg => eg.Goal)
                .Select(eg => new AssignmentReportDto
                {
                    EmployeeName = eg.Employee.Name,
                    GoalTitle = eg.Goal.Title
                })
                .ToListAsync();
        }
        public async Task<List<GoalReportDto>> GetGoalsWithEmployeesReportAsync()
        {
            return await _context.Goals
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
        }
    }
}
