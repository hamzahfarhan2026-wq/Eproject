using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class ServiceAreasController : Controller
    {
        private readonly NexusDbContext _context;

        public ServiceAreasController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            ViewData["ActiveController"] = "ServiceAreas";
            var query = _context.ServiceAreas.Include(s => s.City).AsQueryable();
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
            ViewData["CityId"] = new SelectList(_context.Cities, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceArea serviceArea)
        {
            if (ModelState.IsValid)
            {
                _context.Add(serviceArea);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Service area created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CityId"] = new SelectList(_context.Cities, "Id", "Name", serviceArea.CityId);
            return View(serviceArea);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var sa = await _context.ServiceAreas.Include(s => s.City).FirstOrDefaultAsync(m => m.Id == id);
            return sa == null ? NotFound() : View(sa);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var sa = await _context.ServiceAreas.FindAsync(id);
            if (sa == null) return NotFound();
            ViewData["CityId"] = new SelectList(_context.Cities, "Id", "Name", sa.CityId);
            return View(sa);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ServiceArea serviceArea)
        {
            if (id != serviceArea.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(serviceArea);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Service area updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CityId"] = new SelectList(_context.Cities, "Id", "Name", serviceArea.CityId);
            return View(serviceArea);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var sa = await _context.ServiceAreas.Include(s => s.City).FirstOrDefaultAsync(m => m.Id == id);
            return sa == null ? NotFound() : View(sa);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var sa = await _context.ServiceAreas.FindAsync(id);
            if (sa != null)
            {
                _context.ServiceAreas.Remove(sa);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Service area deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
