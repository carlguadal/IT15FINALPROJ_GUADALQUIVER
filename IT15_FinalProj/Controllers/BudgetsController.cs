using IT15_FinalProj.Data;
using IT15_FinalProj.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IT15_FinalProj.Controllers
{
    public class BudgetsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public BudgetsController(ApplicationDbContext db) => _db = db;

        private bool IsAuth() => HttpContext.Session.GetString("UserId") != null;

        public async Task<IActionResult> Index()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var budgets = await _db.Budgets.Include(b => b.Project).ToListAsync();
            var expenses = await _db.Expenses.Include(e => e.Project).ToListAsync();
            ViewBag.Expenses = expenses;
            return View(budgets);
        }

        public IActionResult Create()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            ViewBag.Projects = new SelectList(_db.Projects.ToList(), "ProjectId", "ProjectName");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Budget model)
        {
            ModelState.Remove("Project");
            model.RemainingBudget = model.TotalBudget - model.UsedBudget;

            if (!ModelState.IsValid)
            {
                ViewBag.Projects = new SelectList(_db.Projects.ToList(), "ProjectId", "ProjectName");
                return View(model);
            }

            _db.Budgets.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Budget record created!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var b = await _db.Budgets.FindAsync(id);
            if (b == null) return NotFound();
            ViewBag.Projects = new SelectList(_db.Projects.ToList(), "ProjectId", "ProjectName", b.ProjectId);
            return View(b);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Budget model)
        {
            if (id != model.BudgetId) return BadRequest();
            ModelState.Remove("Project");
            model.RemainingBudget = model.TotalBudget - model.UsedBudget;

            if (!ModelState.IsValid)
            {
                ViewBag.Projects = new SelectList(_db.Projects.ToList(), "ProjectId", "ProjectName");
                return View(model);
            }

            _db.Budgets.Update(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Budget updated!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            var b = await _db.Budgets.Include(x => x.Project).FirstOrDefaultAsync(x => x.BudgetId == id);
            if (b == null) return NotFound();
            return View(b);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var b = await _db.Budgets.FindAsync(id);
            if (b != null) _db.Budgets.Remove(b);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Budget record deleted!";
            return RedirectToAction(nameof(Index));
        }

        // EXPENSES
        public IActionResult AddExpense()
        {
            if (!IsAuth()) return RedirectToAction("Login", "Auth");
            ViewBag.Projects = new SelectList(_db.Projects.ToList(), "ProjectId", "ProjectName");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> AddExpense(Expense model)
        {
            ModelState.Remove("Project");

            if (!ModelState.IsValid)
            {
                ViewBag.Projects = new SelectList(_db.Projects.ToList(), "ProjectId", "ProjectName");
                return View(model);
            }

            _db.Expenses.Add(model);

            // Update budget used amount
            var budget = await _db.Budgets.FirstOrDefaultAsync(b => b.ProjectId == model.ProjectId);
            if (budget != null)
            {
                budget.UsedBudget += model.Amount;
                budget.RemainingBudget = budget.TotalBudget - budget.UsedBudget;
                _db.Budgets.Update(budget);
            }

            await _db.SaveChangesAsync();
            TempData["Success"] = "Expense logged successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
