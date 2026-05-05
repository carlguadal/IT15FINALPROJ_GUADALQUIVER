using IT15_FinalProj.Data;
using IT15_FinalProj.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT15_FinalProj.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ReportsController(ApplicationDbContext db) => _db = db;

        private bool IsAuth() => HttpContext.Session.GetString("UserId") != null;

        public async Task<IActionResult> Index()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");

            // Analytics data
            ViewBag.ProjectCount = await _db.Projects.CountAsync();
            ViewBag.TaskCount = await _db.Tasks.CountAsync();
            ViewBag.DoneCount = await _db.Tasks.CountAsync(t => t.Status == "Done");
            ViewBag.InProgressCount = await _db.Tasks.CountAsync(t => t.Status == "In Progress");
            ViewBag.PendingCount = await _db.Tasks.CountAsync(t => t.Status == "Pending");
            ViewBag.TotalBudget = await _db.Budgets.SumAsync(b => (decimal?)b.TotalBudget) ?? 0;
            ViewBag.UsedBudget = await _db.Budgets.SumAsync(b => (decimal?)b.UsedBudget) ?? 0;
            ViewBag.TotalHours = await _db.TimeLogs.SumAsync(t => (decimal?)t.HoursWorked) ?? 0;

            var reports = await _db.Reports
                .Include(r => r.Project)
                .Include(r => r.GeneratedByUser)
                .OrderByDescending(r => r.GeneratedDate)
                .ToListAsync();

            return View(reports);
        }

        public IActionResult Create()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            ViewBag.Projects = new SelectList(_db.Projects.ToList(), "ProjectId", "ProjectName");
            ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Report model)
        {
            ModelState.Remove("Project");
            ModelState.Remove("GeneratedByUser");

            int uid = int.Parse(HttpContext.Session.GetString("UserId") ?? "0");
            model.UserId = uid;
            model.GeneratedDate = DateTime.Now;

            _db.Reports.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Report generated successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var r = await _db.Reports.Include(x => x.Project).Include(x => x.GeneratedByUser)
                .FirstOrDefaultAsync(x => x.ReportId == id);
            if (r == null) return NotFound();
            return View(r);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var r = await _db.Reports.FindAsync(id);
            if (r != null) _db.Reports.Remove(r);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Report deleted!";
            return RedirectToAction(nameof(Index));
        }
    }
}
