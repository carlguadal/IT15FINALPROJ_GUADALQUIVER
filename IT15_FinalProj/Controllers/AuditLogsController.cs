using IT15_FinalProj.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT15_FinalProj.Controllers
{
    public class AuditLogsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AuditLogsController(ApplicationDbContext db) => _db = db;

        private bool IsAuth() => HttpContext.Session.GetString("UserId") != null;
        private bool IsAdmin() => HttpContext.Session.GetString("RoleId") is "1" or "2"; // Super Admin or System Admin

        // GET: /AuditLogs
        public async Task<IActionResult> Index(string entityType = "", string action = "", int page = 1)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            if (!IsAdmin())
            {
                TempData["Error"] = "Access denied. Only Super Admin and System Admin can view audit logs.";
                return RedirectToAction("Index", "Dashboard");
            }

            var query = _db.AuditLogs.Include(a => a.User).AsQueryable();

            // Filter by entity type
            if (!string.IsNullOrEmpty(entityType))
            {
                query = query.Where(a => a.EntityType == entityType);
            }

            // Filter by action
            if (!string.IsNullOrEmpty(action))
            {
                query = query.Where(a => a.Action == action);
            }

            // Order by most recent first
            query = query.OrderByDescending(a => a.Timestamp);

            // Pagination
            int pageSize = 50;
            var totalRecords = await query.CountAsync();
            var logs = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.EntityType = entityType;
            ViewBag.Action = action;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            ViewBag.TotalRecords = totalRecords;

            return View(logs);
        }

        // GET: /AuditLogs/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            if (!IsAdmin())
            {
                TempData["Error"] = "Access denied.";
                return RedirectToAction("Index", "Dashboard");
            }

            var log = await _db.AuditLogs
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.AuditLogId == id);

            if (log == null) return NotFound();

            return View(log);
        }
    }
}
