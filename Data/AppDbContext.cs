using Microsoft.EntityFrameworkCore;
using TaskApp.Models;

namespace TaskApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed 5 sample tasks (use fixed dates to keep model deterministic)
            modelBuilder.Entity<TaskItem>().HasData(
                new TaskItem { Id = 1, Title = "Set up PostgreSQL", AssigneeName = "Alice", Priority = "High", Status = "Done", DueDate = new DateTime(2026, 8, 16, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 2, Title = "Create UI Wireframes", AssigneeName = "Bob", Priority = "Medium", Status = "In Progress", DueDate = new DateTime(2026, 8, 17, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 3, Title = "Write API Controllers", AssigneeName = "Charlie", Priority = "High", Status = "To Do", DueDate = new DateTime(2026, 8, 18, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 4, Title = "Configure Git Repo", AssigneeName = "Alice", Priority = "Low", Status = "Done", DueDate = new DateTime(2026, 8, 19, 0, 0, 0, DateTimeKind.Utc) },
                new TaskItem { Id = 5, Title = "Finalize Presentation", AssigneeName = "Bob", Priority = "Medium", Status = "To Do", DueDate = new DateTime(2026, 8, 20, 0, 0, 0, DateTimeKind.Utc) }
            );
        }
    }
}