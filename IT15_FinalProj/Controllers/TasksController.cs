using IT15_FinalProj.Data;
using IT15_FinalProj.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT15_FinalProj.Controllers
{
    public class TasksController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TasksController(ApplicationDbContext db) => _db = db;

        private bool IsAuth() => HttpContext.Session.GetString("UserId") != null;

        public async Task<IActionResult> Index()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var tasks = await _db.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedUser)
                .Where(t => !t.IsArchived)
                .ToListAsync();
            return View(tasks);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var task = await _db.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedUser)
                .Include(t => t.TimeLogs).ThenInclude(tl => tl.User)
                .FirstOrDefaultAsync(t => t.TaskId == id);
            if (task == null) return NotFound();
            return View(task);
        }

        public IActionResult Create()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            ViewBag.Projects = new SelectList(_db.Projects.ToList(), "ProjectId", "ProjectName");
            ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Models.Task model)
        {
            ModelState.Remove("Project");
            ModelState.Remove("AssignedUser");
            ModelState.Remove("TimeLogs");

            if (!ModelState.IsValid)
            {
                ViewBag.Projects = new SelectList(_db.Projects.ToList(), "ProjectId", "ProjectName");
                ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
                return View(model);
            }

            _db.Tasks.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Task created successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var task = await _db.Tasks.FindAsync(id);
            if (task == null) return NotFound();
            ViewBag.Projects = new SelectList(_db.Projects.ToList(), "ProjectId", "ProjectName", task.ProjectId);
            ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName", task.UserId);
            return View(task);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Models.Task model)
        {
            if (id != model.TaskId) return BadRequest();
            ModelState.Remove("Project");
            ModelState.Remove("AssignedUser");
            ModelState.Remove("TimeLogs");

            if (!ModelState.IsValid)
            {
                ViewBag.Projects = new SelectList(_db.Projects.ToList(), "ProjectId", "ProjectName");
                ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
                return View(model);
            }

            _db.Tasks.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Task updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var task = await _db.Tasks
                .Include(t => t.Project)
                .Include(t => t.AssignedUser)
                .FirstOrDefaultAsync(t => t.TaskId == id);
            if (task == null) return NotFound();
            return View(task);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _db.Tasks.FindAsync(id);
            if (task != null)
            {
                task.IsArchived = true;
                _db.Tasks.Update(task);
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = "Task archived successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
