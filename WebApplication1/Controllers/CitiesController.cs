using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class CitiesController : Controller
    {
        private readonly NexusDbContext _context;

        public CitiesController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            ViewData["ActiveController"] = "Cities";
            var query = _context.Cities.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(c => c.Name.Contains(searchString) || (c.Region != null && c.Region.Contains(searchString)));
                ViewData["CurrentFilter"] = searchString;
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderBy(c => c.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(City city)
        {
            if (ModelState.IsValid)
            {
                _context.Add(city);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "City created successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(city);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var city = await _context.Cities.FirstOrDefaultAsync(m => m.Id == id);
            return city == null ? NotFound() : View(city);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var city = await _context.Cities.FindAsync(id);
            return city == null ? NotFound() : View(city);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, City city)
        {
            if (id != city.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(city);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "City updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(city);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var city = await _context.Cities.FirstOrDefaultAsync(m => m.Id == id);
            return city == null ? NotFound() : View(city);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var city = await _context.Cities.FindAsync(id);
            if (city != null)
            {
                _context.Cities.Remove(city);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "City deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
