using IT15_FinalProj.Data;
using IT15_FinalProj.Models;
using IT15_FinalProj.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace IT15_FinalProj.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _db;
        public UsersController(ApplicationDbContext db) => _db = db;

        private bool IsAuth() => HttpContext.Session.GetString("UserId") != null;
        private bool IsAdmin() => HttpContext.Session.GetString("RoleId") is "1" or "2";

        public async Task<IActionResult> Index()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var users = await _db.Users
                .Include(u => u.Role)
                .Where(u => !u.IsArchived)
                .ToListAsync();
            return View(users);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var user = await _db.Users.Include(u => u.Role)
                .Include(u => u.Projects)
                .Include(u => u.Tasks)
                .Include(u => u.TimeLogs)
                .FirstOrDefaultAsync(u => u.UserId == id);
            if (user == null) return NotFound();
            return View(user);
        }

        public IActionResult Create()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            ViewBag.Roles = new SelectList(_db.Roles.ToList(), "RoleId", "RoleName");
            return View(new RegisterViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = new SelectList(_db.Roles.ToList(), "RoleId", "RoleName");
                return View(model);
            }

            var exists = await _db.Users.AnyAsync(u => u.UserName == model.UserName || u.Email == model.Email);
            if (exists)
            {
                ModelState.AddModelError("", "Username or email already exists.");
                ViewBag.Roles = new SelectList(_db.Roles.ToList(), "RoleId", "RoleName");
                return View(model);
            }

            var user = new User
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.UserName,
                Password = HashPassword(model.Password),
                RoleId = model.RoleId,
                Status = "Active",
                CreatedAt = DateTime.Now
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            TempData["Success"] = "User created successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var user = await _db.Users.FindAsync(id);
            if (user == null) return NotFound();
            ViewBag.Roles = new SelectList(_db.Roles.ToList(), "RoleId", "RoleName", user.RoleId);
            return View(user);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, User model)
        {
            if (id != model.UserId) return BadRequest();
            ModelState.Remove("Password");
            ModelState.Remove("Role");
            ModelState.Remove("Projects");
            ModelState.Remove("Tasks");
            ModelState.Remove("TimeLogs");
            ModelState.Remove("Reports");
            ModelState.Remove("Resource");

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = new SelectList(_db.Roles.ToList(), "RoleId", "RoleName");
                return View(model);
            }

            var existing = await _db.Users.FindAsync(id);
            if (existing == null) return NotFound();

            existing.FirstName = model.FirstName;
            existing.LastName = model.LastName;
            existing.Email = model.Email;
            existing.UserName = model.UserName;
            existing.RoleId = model.RoleId;
            existing.Status = model.Status;

            _db.Users.Update(existing);
            await _db.SaveChangesAsync();
            TempData["Success"] = "User updated successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user != null)
            {
                user.IsArchived = true;
                _db.Users.Update(user);
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = "User archived successfully!";
            return RedirectToAction(nameof(Index));
        }

        // Roles Management
        public async Task<IActionResult> Roles()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var roles = await _db.Roles.Include(r => r.Users).ToListAsync();
            return View(roles);
        }

        public IActionResult CreateRole() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRole(Role model)
        {
            ModelState.Remove("Users");
            if (!ModelState.IsValid) return View(model);
            _db.Roles.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Role created!";
            return RedirectToAction(nameof(Roles));
        }

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
