using System.Text.Json.Serialization;

namespace HRMSApp.Models
{
    public class Goal
    {
        public int GoalId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime Deadline { get; set; }
 [JsonIgnore]
        public ICollection<EmployeeGoal> EmployeeGoals { get; set; } = new List<EmployeeGoal>();
    }
}
