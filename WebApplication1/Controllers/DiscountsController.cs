using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class DiscountsController : Controller
    {
        private readonly NexusDbContext _context;

        public DiscountsController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            ViewData["ActiveController"] = "Discounts";
            var query = _context.Discounts.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(d => d.Code.Contains(searchString) || d.Name.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderBy(d => d.Code).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Discount discount)
        {
            if (ModelState.IsValid)
            {
                _context.Add(discount);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Discount created successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(discount);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var d = await _context.Discounts.FirstOrDefaultAsync(m => m.Id == id);
            return d == null ? NotFound() : View(d);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var d = await _context.Discounts.FindAsync(id);
            return d == null ? NotFound() : View(d);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Discount discount)
        {
            if (id != discount.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(discount);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Discount updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(discount);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var d = await _context.Discounts.FirstOrDefaultAsync(m => m.Id == id);
            return d == null ? NotFound() : View(d);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var d = await _context.Discounts.FindAsync(id);
            if (d != null)
            {
                _context.Discounts.Remove(d);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Discount deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
