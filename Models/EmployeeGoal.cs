
namespace HRMSApp.Models
{
    public class EmployeeGoal
    {
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public int GoalId { get; set; }
        public Goal Goal { get; set; } = null!;
    }
}
