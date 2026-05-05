using IT15_FinalProj.Models;
using Microsoft.EntityFrameworkCore;

namespace IT15_FinalProj.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Models.Task> Tasks { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<ProjectResource> ProjectResources { get; set; }
        public DbSet<TimeLog> TimeLogs { get; set; }
        public DbSet<Budget> Budgets { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Prevent cascade delete cycles
            modelBuilder.Entity<Project>()
                .HasOne(p => p.ProjectManager)
                .WithMany(u => u.Projects)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Models.Task>()
                .HasOne(t => t.AssignedUser)
                .WithMany(u => u.Tasks)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Models.Task>()
                .HasOne(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TimeLog>()
                .HasOne(tl => tl.User)
                .WithMany(u => u.TimeLogs)
                .HasForeignKey(tl => tl.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TimeLog>()
                .HasOne(tl => tl.Task)
                .WithMany(t => t.TimeLogs)
                .HasForeignKey(tl => tl.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Resource>()
                .HasOne(r => r.User)
                .WithOne(u => u.Resource)
                .HasForeignKey<Resource>(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.GeneratedByUser)
                .WithMany(u => u.Reports)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Report>()
                .HasOne(r => r.Project)
                .WithMany(p => p.Reports)
                .HasForeignKey(r => r.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Budget>()
                .HasOne(b => b.Project)
                .WithOne(p => p.BudgetDetails)
                .HasForeignKey<Budget>(b => b.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Expense>()
                .HasOne(e => e.Project)
                .WithMany(p => p.Expenses)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProjectResource>()
                .HasOne(pr => pr.Project)
                .WithMany(p => p.ProjectResources)
                .HasForeignKey(pr => pr.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProjectResource>()
                .HasOne(pr => pr.Resource)
                .WithMany(r => r.ProjectResources)
                .HasForeignKey(pr => pr.ResourceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AuditLog>()
                .HasOne(al => al.User)
                .WithMany()
                .HasForeignKey(al => al.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed Roles
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleId = 1, RoleName = "Super Admin", Description = "Full system access" },
                new Role { RoleId = 2, RoleName = "System Admin", Description = "DB & system management" },
                new Role { RoleId = 3, RoleName = "Project Manager", Description = "Manages projects and reports" },
                new Role { RoleId = 4, RoleName = "Finance Officer", Description = "Budget and expense tracking" },
                new Role { RoleId = 5, RoleName = "Resource Manager", Description = "Manages team resources" },
                new Role { RoleId = 6, RoleName = "Team Lead", Description = "Assigns tasks and monitors team" },
                new Role { RoleId = 7, RoleName = "Developer", Description = "Logs time and submits outputs" }
            );

            // Seed Admin User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    FirstName = "Super",
                    LastName = "Admin",
                    Email = "admin@synchrono.com",
                    UserName = "admin",
                    Password = BCryptNet.HashPassword("Admin@123"),
                    RoleId = 1,
                    Status = "Active",
                    CreatedAt = new DateTime(2025, 1, 1)
                }
            );
        }
    }

    // Simple BCrypt wrapper (we'll use a helper class)
    internal static class BCryptNet
    {
        public static string HashPassword(string password)
        {
            // Simple SHA256 hash for seeding — real auth uses BCrypt
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
