using IT15_FinalProj.Data;
using IT15_FinalProj.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT15_FinalProj.Controllers
{
    public class TimeLogsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public TimeLogsController(ApplicationDbContext db) => _db = db;

        private bool IsAuth() => HttpContext.Session.GetString("UserId") != null;

        public async Task<IActionResult> Index()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var logs = await _db.TimeLogs
                .Include(t => t.Task).ThenInclude(t => t!.Project)
                .Include(t => t.User)
                .OrderByDescending(t => t.LogDate)
                .ToListAsync();
            return View(logs);
        }

        public IActionResult Create()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            ViewBag.Tasks = new SelectList(_db.Tasks.Include(t => t.Project).ToList().Select(t => new { t.TaskId, Display = t.Title + " [" + t.Project?.ProjectName + "]" }), "TaskId", "Display");
            ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TimeLog model)
        {
            ModelState.Remove("Task");
            ModelState.Remove("User");

            if (!ModelState.IsValid)
            {
                ViewBag.Tasks = new SelectList(_db.Tasks.ToList(), "TaskId", "Title");
                ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
                return View(model);
            }

            _db.TimeLogs.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Time log added!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var log = await _db.TimeLogs.FindAsync(id);
            if (log == null) return NotFound();
            ViewBag.Tasks = new SelectList(_db.Tasks.ToList(), "TaskId", "Title", log.TaskId);
            ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName", log.UserId);
            return View(log);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TimeLog model)
        {
            if (id != model.TimeLogId) return BadRequest();
            ModelState.Remove("Task");
            ModelState.Remove("User");

            if (!ModelState.IsValid)
            {
                ViewBag.Tasks = new SelectList(_db.Tasks.ToList(), "TaskId", "Title");
                ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
                return View(model);
            }

            _db.TimeLogs.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Time log updated!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var log = await _db.TimeLogs
                .Include(t => t.Task)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TimeLogId == id);
            if (log == null) return NotFound();
            return View(log);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var log = await _db.TimeLogs.FindAsync(id);
            if (log != null) _db.TimeLogs.Remove(log);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Time log deleted!";
            return RedirectToAction(nameof(Index));
        }
    }
}
