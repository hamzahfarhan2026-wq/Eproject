using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin,Technical")]
    public class FeasibilityAssessmentsController : Controller
    {
        private readonly NexusDbContext _context;

        public FeasibilityAssessmentsController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(int page = 1)
        {
            ViewData["ActiveController"] = "FeasibilityAssessments";
            var query = _context.FeasibilityAssessments.Include(f => f.ConnectionOrder).ThenInclude(co => co.Customer).AsQueryable();
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(f => f.AssessmentDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create()
        {
            var pendingOrders = _context.ConnectionOrders
                .Include(co => co.Customer)
                .Where(co => co.Status == "Approved" && co.FeasibilityAssessment == null)
                .ToList();
            ViewData["ConnectionOrderId"] = new SelectList(pendingOrders, "Id", "OrderNumber");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FeasibilityAssessment feasibilityAssessment)
        {
            if (ModelState.IsValid)
            {
                var connectionOrder = await _context.ConnectionOrders.FindAsync(feasibilityAssessment.ConnectionOrderId);
                if (connectionOrder == null)
                {
                    ModelState.AddModelError(string.Empty, "Connection order not found.");
                }
                else if (connectionOrder.FeasibilityAssessment != null)
                {
                    ModelState.AddModelError(string.Empty, "A feasibility assessment already exists for this connection order.");
                }
                else
                {
                    _context.Add(feasibilityAssessment);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Feasibility assessment created successfully.";
                    return RedirectToAction(nameof(Index));
                }
            }
            var pendingOrders = _context.ConnectionOrders
                .Include(co => co.Customer)
                .Where(co => co.Status == "Approved" && co.FeasibilityAssessment == null)
                .ToList();
            ViewData["ConnectionOrderId"] = new SelectList(pendingOrders, "Id", "OrderNumber", feasibilityAssessment.ConnectionOrderId);
            return View(feasibilityAssessment);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var fa = await _context.FeasibilityAssessments.Include(f => f.ConnectionOrder).ThenInclude(co => co.Customer).FirstOrDefaultAsync(m => m.Id == id);
            return fa == null ? NotFound() : View(fa);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var fa = await _context.FeasibilityAssessments.FindAsync(id);
            if (fa == null) return NotFound();
            return View(fa);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, FeasibilityAssessment feasibilityAssessment)
        {
            if (id != feasibilityAssessment.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(feasibilityAssessment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Feasibility assessment updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(feasibilityAssessment);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var fa = await _context.FeasibilityAssessments.Include(f => f.ConnectionOrder).ThenInclude(co => co.Customer).FirstOrDefaultAsync(m => m.Id == id);
            return fa == null ? NotFound() : View(fa);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var fa = await _context.FeasibilityAssessments.FindAsync(id);
            if (fa != null)
            {
                _context.FeasibilityAssessments.Remove(fa);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Feasibility assessment deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
