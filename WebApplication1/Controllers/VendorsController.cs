using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class VendorsController : Controller
    {
        private readonly NexusDbContext _context;

        public VendorsController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            ViewData["ActiveController"] = "Vendors";
            var query = _context.Vendors.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(v => v.Name.Contains(searchString) || v.VendorCode.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderBy(v => v.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Vendor vendor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(vendor);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Vendor created successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(vendor);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var v = await _context.Vendors.FirstOrDefaultAsync(m => m.Id == id);
            return v == null ? NotFound() : View(v);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var v = await _context.Vendors.FindAsync(id);
            return v == null ? NotFound() : View(v);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Vendor vendor)
        {
            if (id != vendor.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(vendor);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Vendor updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(vendor);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var v = await _context.Vendors.FirstOrDefaultAsync(m => m.Id == id);
            return v == null ? NotFound() : View(v);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var v = await _context.Vendors.FindAsync(id);
            if (v != null)
            {
                _context.Vendors.Remove(v);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Vendor deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
