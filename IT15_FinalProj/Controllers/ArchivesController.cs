using IT15_FinalProj.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT15_FinalProj.Controllers
{
    public class ArchivesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ArchivesController(ApplicationDbContext db) => _db = db;

        private bool IsAuth() => HttpContext.Session.GetString("UserId") != null;
        private bool IsAdmin() => HttpContext.Session.GetString("RoleId") is "1" or "2"; // Super Admin or System Admin

        // GET: /Archives?type=projects
        public async Task<IActionResult> Index(string type = "projects")
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            if (!IsAdmin())
            {
                TempData["Error"] = "Access denied. Only Super Admin and System Admin can view archives.";
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.CurrentType = type.ToLower();

            switch (type.ToLower())
            {
                case "projects":
                    var projects = await _db.Projects
                        .Include(p => p.ProjectManager)
                        .Where(p => p.IsArchived)
                        .ToListAsync();
                    ViewBag.Projects = projects;
                    break;

                case "tasks":
                    var tasks = await _db.Tasks
                        .Include(t => t.Project)
                        .Include(t => t.AssignedUser)
                        .Where(t => t.IsArchived)
                        .ToListAsync();
                    ViewBag.Tasks = tasks;
                    break;

                case "users":
                    var users = await _db.Users
                        .Include(u => u.Role)
                        .Where(u => u.IsArchived)
                        .ToListAsync();
                    ViewBag.Users = users;
                    break;

                case "resources":
                    var resources = await _db.Resources
                        .Include(r => r.User)
                        .Where(r => r.IsArchived)
                        .ToListAsync();
                    ViewBag.Resources = resources;
                    break;

                default:
                    return RedirectToAction("Index", new { type = "projects" });
            }

            return View();
        }

        // POST: /Archives/RestoreProject/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreProject(int id)
        {
            if (!IsAuth() || !IsAdmin()) return Forbid();

            var project = await _db.Projects.FindAsync(id);
            if (project != null)
            {
                project.IsArchived = false;
                _db.Projects.Update(project);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Project restored successfully!";
            }
            return RedirectToAction("Index", new { type = "projects" });
        }

        // POST: /Archives/RestoreTask/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreTask(int id)
        {
            if (!IsAuth() || !IsAdmin()) return Forbid();

            var task = await _db.Tasks.FindAsync(id);
            if (task != null)
            {
                task.IsArchived = false;
                _db.Tasks.Update(task);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Task restored successfully!";
            }
            return RedirectToAction("Index", new { type = "tasks" });
        }

        // POST: /Archives/RestoreUser/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreUser(int id)
        {
            if (!IsAuth() || !IsAdmin()) return Forbid();

            var user = await _db.Users.FindAsync(id);
            if (user != null)
            {
                user.IsArchived = false;
                _db.Users.Update(user);
                await _db.SaveChangesAsync();
                TempData["Success"] = "User restored successfully!";
            }
            return RedirectToAction("Index", new { type = "users" });
        }

        // POST: /Archives/RestoreResource/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreResource(int id)
        {
            if (!IsAuth() || !IsAdmin()) return Forbid();

            var resource = await _db.Resources.FindAsync(id);
            if (resource != null)
            {
                resource.IsArchived = false;
                _db.Resources.Update(resource);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Resource restored successfully!";
            }
            return RedirectToAction("Index", new { type = "resources" });
        }
    }
}
