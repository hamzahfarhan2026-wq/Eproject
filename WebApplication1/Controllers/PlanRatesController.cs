using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PlanRatesController : Controller
    {
        private readonly NexusDbContext _context;

        public PlanRatesController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(int page = 1)
        {
            ViewData["ActiveController"] = "PlanRates";
            var query = _context.PlanRates.Include(p => p.ServicePlan).AsQueryable();
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderBy(p => p.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PlanRate planRate)
        {
            if (ModelState.IsValid)
            {
                _context.Add(planRate);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Plan rate created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans, "Id", "Name", planRate.ServicePlanId);
            return View(planRate);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var pr = await _context.PlanRates.Include(p => p.ServicePlan).FirstOrDefaultAsync(m => m.Id == id);
            return pr == null ? NotFound() : View(pr);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var pr = await _context.PlanRates.FindAsync(id);
            if (pr == null) return NotFound();
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans, "Id", "Name", pr.ServicePlanId);
            return View(pr);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PlanRate planRate)
        {
            if (id != planRate.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(planRate);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Plan rate updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans, "Id", "Name", planRate.ServicePlanId);
            return View(planRate);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var pr = await _context.PlanRates.Include(p => p.ServicePlan).FirstOrDefaultAsync(m => m.Id == id);
            return pr == null ? NotFound() : View(pr);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var pr = await _context.PlanRates.FindAsync(id);
            if (pr != null)
            {
                _context.PlanRates.Remove(pr);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Plan rate deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
