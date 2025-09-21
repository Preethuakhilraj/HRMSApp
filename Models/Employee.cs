using System.Text.Json.Serialization;

namespace HRMSApp.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Department { get; set; } = "";
        [JsonIgnore]
        public ICollection<EmployeeGoal> EmployeeGoals { get; set; } = new List<EmployeeGoal>();
    }
}
