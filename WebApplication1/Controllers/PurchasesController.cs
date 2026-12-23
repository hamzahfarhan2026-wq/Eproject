using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PurchasesController : Controller
    {
        private readonly NexusDbContext _context;

        public PurchasesController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            ViewData["ActiveController"] = "Purchases";
            var query = _context.Purchases.Include(p => p.Vendor).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(p => p.PurchaseNumber.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(p => p.PurchaseDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["VendorId"] = new SelectList(_context.Vendors.Where(v => v.IsActive), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Purchase purchase)
        {
            if (ModelState.IsValid)
            {
                _context.Add(purchase);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Purchase created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["VendorId"] = new SelectList(_context.Vendors.Where(v => v.IsActive), "Id", "Name", purchase.VendorId);
            return View(purchase);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var p = await _context.Purchases.Include(p => p.Vendor).Include(p => p.PurchaseItems).ThenInclude(pi => pi.Product).FirstOrDefaultAsync(m => m.Id == id);
            return p == null ? NotFound() : View(p);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var p = await _context.Purchases.FindAsync(id);
            if (p == null) return NotFound();
            ViewData["VendorId"] = new SelectList(_context.Vendors.Where(v => v.IsActive), "Id", "Name", p.VendorId);
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Purchase purchase)
        {
            if (id != purchase.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(purchase);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Purchase updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["VendorId"] = new SelectList(_context.Vendors.Where(v => v.IsActive), "Id", "Name", purchase.VendorId);
            return View(purchase);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var p = await _context.Purchases.Include(p => p.Vendor).FirstOrDefaultAsync(m => m.Id == id);
            return p == null ? NotFound() : View(p);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var p = await _context.Purchases.FindAsync(id);
            if (p != null)
            {
                _context.Purchases.Remove(p);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Purchase deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
