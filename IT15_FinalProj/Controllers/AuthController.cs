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
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AuthController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /Auth/Login
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserId") != null)
                return RedirectToAction("Index", "Dashboard");
            return View();
        }

        // POST: /Auth/Login
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var hashed = HashPassword(model.Password);
            var user = await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserName == model.UserName && u.Password == hashed);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(model);
            }

            if (user.Status != "Active")
            {
                ModelState.AddModelError("", "Your account is inactive. Contact administrator.");
                return View(model);
            }

            HttpContext.Session.SetString("UserId", user.UserId.ToString());
            HttpContext.Session.SetString("UserName", user.UserName);
            HttpContext.Session.SetString("UserFullName", user.FullName);
            HttpContext.Session.SetString("RoleId", user.RoleId.ToString());
            HttpContext.Session.SetString("RoleName", user.Role?.RoleName ?? "");

            return RedirectToAction("Index", "Dashboard");
        }

        // GET: /Auth/Register
        public IActionResult Register()
        {
            ViewBag.Roles = new SelectList(_db.Roles.ToList(), "RoleId", "RoleName");
            return View();
        }

        // POST: /Auth/Register
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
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

            TempData["Success"] = "Registration successful! Please log in.";
            return RedirectToAction("Login");
        }

        // GET: /Auth/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
