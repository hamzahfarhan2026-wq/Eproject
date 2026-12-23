using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ServicePlansController : Controller
    {
        private readonly NexusDbContext _context;

        public ServicePlansController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            ViewData["ActiveController"] = "ServicePlans";
            var query = _context.ServicePlans.Include(s => s.ConnectionType).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(s => s.Name.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderBy(s => s.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["ConnectionTypeId"] = new SelectList(_context.ConnectionTypes, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServicePlan servicePlan)
        {
            if (ModelState.IsValid)
            {
                _context.Add(servicePlan);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Service plan created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["ConnectionTypeId"] = new SelectList(_context.ConnectionTypes, "Id", "Name", servicePlan.ConnectionTypeId);
            return View(servicePlan);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var sp = await _context.ServicePlans.Include(s => s.ConnectionType).FirstOrDefaultAsync(m => m.Id == id);
            return sp == null ? NotFound() : View(sp);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var sp = await _context.ServicePlans.FindAsync(id);
            if (sp == null) return NotFound();
            ViewData["ConnectionTypeId"] = new SelectList(_context.ConnectionTypes, "Id", "Name", sp.ConnectionTypeId);
            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ServicePlan servicePlan)
        {
            if (id != servicePlan.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(servicePlan);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Service plan updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["ConnectionTypeId"] = new SelectList(_context.ConnectionTypes, "Id", "Name", servicePlan.ConnectionTypeId);
            return View(servicePlan);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var sp = await _context.ServicePlans.Include(s => s.ConnectionType).FirstOrDefaultAsync(m => m.Id == id);
            return sp == null ? NotFound() : View(sp);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var sp = await _context.ServicePlans.FindAsync(id);
            if (sp != null)
            {
                _context.ServicePlans.Remove(sp);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Service plan deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
