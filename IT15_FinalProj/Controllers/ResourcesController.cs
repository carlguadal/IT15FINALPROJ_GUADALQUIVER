using IT15_FinalProj.Data;
using IT15_FinalProj.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT15_FinalProj.Controllers
{
    public class ResourcesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public ResourcesController(ApplicationDbContext db) => _db = db;

        private bool IsAuth() => HttpContext.Session.GetString("UserId") != null;

        public async Task<IActionResult> Index()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var resources = await _db.Resources
                .Include(r => r.User)
                .Where(r => !r.IsArchived)
                .ToListAsync();
            return View(resources);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var r = await _db.Resources
                .Include(x => x.User)
                .Include(x => x.ProjectResources).ThenInclude(pr => pr.Project)
                .FirstOrDefaultAsync(x => x.ResourceId == id);
            if (r == null) return NotFound();
            return View(r);
        }

        public IActionResult Create()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Resource model)
        {
            ModelState.Remove("User");
            ModelState.Remove("ProjectResources");

            if (!ModelState.IsValid)
            {
                ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
                return View(model);
            }

            _db.Resources.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Resource added successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var r = await _db.Resources.FindAsync(id);
            if (r == null) return NotFound();
            ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName", r.UserId);
            return View(r);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Resource model)
        {
            if (id != model.ResourceId) return BadRequest();
            ModelState.Remove("User");
            ModelState.Remove("ProjectResources");

            if (!ModelState.IsValid)
            {
                ViewBag.Users = new SelectList(_db.Users.Select(u => new { u.UserId, FullName = u.FirstName + " " + u.LastName }).ToList(), "UserId", "FullName");
                return View(model);
            }

            _db.Resources.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Resource updated!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var r = await _db.Resources.Include(x => x.User).FirstOrDefaultAsync(x => x.ResourceId == id);
            if (r == null) return NotFound();
            return View(r);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var r = await _db.Resources.FindAsync(id);
            if (r != null)
            {
                r.IsArchived = true;
                _db.Resources.Update(r);
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = "Resource archived successfully!";
            return RedirectToAction(nameof(Index));
        }

        // Assign resource to project
        public IActionResult Assign()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            ViewBag.Projects = new SelectList(_db.Projects.ToList(), "ProjectId", "ProjectName");
            ViewBag.Resources = new SelectList(_db.Resources.Include(r => r.User).ToList().Select(r => new { r.ResourceId, Display = r.User?.FullName + " (" + r.SkillSet + ")" }), "ResourceId", "Display");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(ProjectResource model)
        {
            ModelState.Remove("Project");
            ModelState.Remove("Resource");

            _db.ProjectResources.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Resource assigned to project!";
            return RedirectToAction(nameof(Index));
        }
    }
}
