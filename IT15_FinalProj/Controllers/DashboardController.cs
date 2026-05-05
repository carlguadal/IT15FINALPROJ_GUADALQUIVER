using IT15_FinalProj.Data;
using IT15_FinalProj.Models.ViewModels;
using IT15_FinalProj.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT15_FinalProj.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _db;

        public DashboardController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("UserId") == null)
                return RedirectToAction("Login", "Auth");

            int roleId = int.Parse(HttpContext.Session.GetString("RoleId") ?? "0");
            int userId = int.Parse(HttpContext.Session.GetString("UserId") ?? "0");

            var dashboardType = RolePermissions.GetDashboardType(roleId);

            // Return different dashboard views based on role
            return dashboardType switch
            {
                "SuperAdmin" => await SuperAdminDashboard(userId),
                "SystemAdmin" => await SystemAdminDashboard(userId),
                "ProjectManager" => await ProjectManagerDashboard(userId),
                "FinanceOfficer" => await FinanceOfficerDashboard(userId),
                "ResourceManager" => await ResourceManagerDashboard(userId),
                "TeamLead" => await TeamLeadDashboard(userId),
                "Developer" => await DeveloperDashboard(userId),
                _ => await DefaultDashboard(userId)
            };
        }

        private async Task<IActionResult> SuperAdminDashboard(int userId)
        {
            var vm = new DashboardViewModel
            {
                TotalProjects = await _db.Projects.CountAsync(),
                TotalTasks = await _db.Tasks.CountAsync(),
                TotalUsers = await _db.Users.CountAsync(),
                TotalResources = await _db.Resources.CountAsync(),
                TotalBudget = await _db.Budgets.SumAsync(b => (decimal?)b.TotalBudget) ?? 0,
                TotalUsedBudget = await _db.Budgets.SumAsync(b => (decimal?)b.UsedBudget) ?? 0,
                TotalExpenses = await _db.Expenses.SumAsync(e => (decimal?)e.Amount) ?? 0,
                TasksDone = await _db.Tasks.CountAsync(t => t.Status == "Done"),
                TasksInProgress = await _db.Tasks.CountAsync(t => t.Status == "In Progress"),
                TasksPending = await _db.Tasks.CountAsync(t => t.Status == "Pending"),
                ProjectsOngoing = await _db.Projects.CountAsync(p => p.Status == "Ongoing"),
                ProjectsCompleted = await _db.Projects.CountAsync(p => p.Status == "Completed"),
                RecentProjects = await _db.Projects.Include(p => p.ProjectManager).OrderByDescending(p => p.ProjectId).Take(5).ToListAsync(),
                RecentTasks = await _db.Tasks.Include(t => t.Project).Include(t => t.AssignedUser).OrderByDescending(t => t.TaskId).Take(5).ToListAsync(),
                RecentUsers = await _db.Users.Include(u => u.Role).OrderByDescending(u => u.UserId).Take(5).ToListAsync(),
                CurrentUser = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId)
            };
            return View("SuperAdminDashboard", vm);
        }

        private async Task<IActionResult> SystemAdminDashboard(int userId)
        {
            var vm = new DashboardViewModel
            {
                TotalProjects = await _db.Projects.CountAsync(),
                TotalTasks = await _db.Tasks.CountAsync(),
                TotalUsers = await _db.Users.CountAsync(),
                TotalResources = await _db.Resources.CountAsync(),
                CurrentUser = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId)
            };
            return View("SystemAdminDashboard", vm);
        }

        private async Task<IActionResult> ProjectManagerDashboard(int userId)
        {
            var vm = new DashboardViewModel
            {
                TotalProjects = await _db.Projects.CountAsync(p => p.UserId == userId),
                TotalTasks = await _db.Tasks.CountAsync(),
                TasksDone = await _db.Tasks.CountAsync(t => t.Status == "Done"),
                TasksInProgress = await _db.Tasks.CountAsync(t => t.Status == "In Progress"),
                TasksPending = await _db.Tasks.CountAsync(t => t.Status == "Pending"),
                ProjectsOngoing = await _db.Projects.CountAsync(p => p.UserId == userId && p.Status == "Ongoing"),
                ProjectsCompleted = await _db.Projects.CountAsync(p => p.UserId == userId && p.Status == "Completed"),
                RecentProjects = await _db.Projects.Include(p => p.ProjectManager).Where(p => p.UserId == userId).OrderByDescending(p => p.ProjectId).Take(5).ToListAsync(),
                RecentTasks = await _db.Tasks.Include(t => t.Project).Include(t => t.AssignedUser).OrderByDescending(t => t.TaskId).Take(5).ToListAsync(),
                CurrentUser = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId)
            };
            return View("ProjectManagerDashboard", vm);
        }

        private async Task<IActionResult> FinanceOfficerDashboard(int userId)
        {
            var vm = new DashboardViewModel
            {
                TotalProjects = await _db.Projects.CountAsync(),
                TotalBudget = await _db.Budgets.SumAsync(b => (decimal?)b.TotalBudget) ?? 0,
                TotalUsedBudget = await _db.Budgets.SumAsync(b => (decimal?)b.UsedBudget) ?? 0,
                TotalExpenses = await _db.Expenses.SumAsync(e => (decimal?)e.Amount) ?? 0,
                CurrentUser = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId)
            };
            return View("FinanceOfficerDashboard", vm);
        }

        private async Task<IActionResult> ResourceManagerDashboard(int userId)
        {
            var vm = new DashboardViewModel
            {
                TotalResources = await _db.Resources.CountAsync(),
                TotalProjects = await _db.Projects.CountAsync(),
                TotalUsers = await _db.Users.CountAsync(),
                CurrentUser = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId)
            };
            return View("ResourceManagerDashboard", vm);
        }

        private async Task<IActionResult> TeamLeadDashboard(int userId)
        {
            var vm = new DashboardViewModel
            {
                TotalTasks = await _db.Tasks.CountAsync(),
                TasksDone = await _db.Tasks.CountAsync(t => t.Status == "Done"),
                TasksInProgress = await _db.Tasks.CountAsync(t => t.Status == "In Progress"),
                TasksPending = await _db.Tasks.CountAsync(t => t.Status == "Pending"),
                RecentTasks = await _db.Tasks.Include(t => t.Project).Include(t => t.AssignedUser).OrderByDescending(t => t.TaskId).Take(10).ToListAsync(),
                CurrentUser = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId)
            };
            return View("TeamLeadDashboard", vm);
        }

        private async Task<IActionResult> DeveloperDashboard(int userId)
        {
            var vm = new DashboardViewModel
            {
                TotalTasks = await _db.Tasks.CountAsync(t => t.UserId == userId),
                TasksDone = await _db.Tasks.CountAsync(t => t.UserId == userId && t.Status == "Done"),
                TasksInProgress = await _db.Tasks.CountAsync(t => t.UserId == userId && t.Status == "In Progress"),
                TasksPending = await _db.Tasks.CountAsync(t => t.UserId == userId && t.Status == "Pending"),
                RecentTasks = await _db.Tasks.Include(t => t.Project).Where(t => t.UserId == userId).OrderByDescending(t => t.TaskId).Take(10).ToListAsync(),
                CurrentUser = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId)
            };
            return View("DeveloperDashboard", vm);
        }

        private async Task<IActionResult> DefaultDashboard(int userId)
        {
            var vm = new DashboardViewModel
            {
                CurrentUser = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId)
            };
            return View("Index", vm);
        }
    }
}
