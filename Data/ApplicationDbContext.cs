
using HRMSApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HRMSApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Goal> Goals { get; set; }
        public DbSet<EmployeeGoal> EmployeeGoals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmployeeGoal>()
                .HasKey(eg => new { eg.EmployeeId, eg.GoalId });

            modelBuilder.Entity<EmployeeGoal>()
                .HasOne(eg => eg.Employee)
                .WithMany(e => e.EmployeeGoals)
                .HasForeignKey(eg => eg.EmployeeId);

            modelBuilder.Entity<EmployeeGoal>()
                .HasOne(eg => eg.Goal)
                .WithMany(g => g.EmployeeGoals)
                .HasForeignKey(eg => eg.GoalId);
        }
    }
}
