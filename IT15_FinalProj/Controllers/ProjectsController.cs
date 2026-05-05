using IT15_FinalProj.Data;
using IT15_FinalProj.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT15_FinalProj.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ProjectsController(ApplicationDbContext db) => _db = db;

        private bool IsAuth() => HttpContext.Session.GetString("UserId") != null;

        // GET: /Projects
        public async Task<IActionResult> Index()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var projects = await _db.Projects
                .Include(p => p.ProjectManager)
                .Where(p => !p.IsArchived)
                .ToListAsync();
            return View(projects);
        }

        // GET: /Projects/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var p = await _db.Projects
                .Include(x => x.ProjectManager)
                .Include(x => x.Tasks)
                .Include(x => x.BudgetDetails)
                .Include(x => x.Expenses)
                .Include(x => x.ProjectResources).ThenInclude(pr => pr.Resource).ThenInclude(r => r!.User)
                .FirstOrDefaultAsync(x => x.ProjectId == id);
            if (p == null) return NotFound();
            return View(p);
        }

        // GET: /Projects/Create
        public IActionResult Create()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            ViewBag.Managers = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
            return View();
        }

        // POST: /Projects/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Project model)
        {
            ModelState.Remove("ProjectManager");
            ModelState.Remove("Tasks");
            ModelState.Remove("ProjectResources");
            ModelState.Remove("Reports");
            ModelState.Remove("BudgetDetails");
            ModelState.Remove("Expenses");

            if (!ModelState.IsValid)
            {
                ViewBag.Managers = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
                return View(model);
            }

            _db.Projects.Add(model);
            await _db.SaveChangesAsync();

            // Create a Budget record automatically
            _db.Budgets.Add(new Budget
            {
                ProjectId = model.ProjectId,
                TotalBudget = model.Budget,
                UsedBudget = 0,
                RemainingBudget = model.Budget
            });
            await _db.SaveChangesAsync();

            TempData["Success"] = "Project created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Projects/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var p = await _db.Projects.FindAsync(id);
            if (p == null) return NotFound();
            ViewBag.Managers = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName", p.UserId);
            return View(p);
        }

        // POST: /Projects/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Project model)
        {
            if (id != model.ProjectId) return BadRequest();
            ModelState.Remove("ProjectManager");
            ModelState.Remove("Tasks");
            ModelState.Remove("ProjectResources");
            ModelState.Remove("Reports");
            ModelState.Remove("BudgetDetails");
            ModelState.Remove("Expenses");

            if (!ModelState.IsValid)
            {
                ViewBag.Managers = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
                return View(model);
            }

            _db.Projects.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Project updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Projects/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var p = await _db.Projects.Include(x => x.ProjectManager).FirstOrDefaultAsync(x => x.ProjectId == id);
            if (p == null) return NotFound();
            return View(p);
        }

        // POST: /Projects/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var p = await _db.Projects.FindAsync(id);
            if (p != null)
            {
                p.IsArchived = true;
                _db.Projects.Update(p);
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = "Project archived successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
