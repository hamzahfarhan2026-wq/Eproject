using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PurchaseItemsController : Controller
    {
        private readonly NexusDbContext _context;

        public PurchaseItemsController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(int page = 1)
        {
            ViewData["ActiveController"] = "PurchaseItems";
            var query = _context.PurchaseItems.Include(pi => pi.Purchase).Include(pi => pi.Product).AsQueryable();
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderBy(pi => pi.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["PurchaseId"] = new SelectList(_context.Purchases, "Id", "PurchaseNumber");
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseItem purchaseItem)
        {
            if (ModelState.IsValid)
            {
                purchaseItem.Amount = purchaseItem.Quantity * purchaseItem.UnitPrice;
                _context.Add(purchaseItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Purchase item created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["PurchaseId"] = new SelectList(_context.Purchases, "Id", "PurchaseNumber", purchaseItem.PurchaseId);
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "Id", "Name", purchaseItem.ProductId);
            return View(purchaseItem);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var pi = await _context.PurchaseItems.Include(pi => pi.Purchase).Include(pi => pi.Product).FirstOrDefaultAsync(m => m.Id == id);
            return pi == null ? NotFound() : View(pi);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var pi = await _context.PurchaseItems.FindAsync(id);
            if (pi == null) return NotFound();
            ViewData["PurchaseId"] = new SelectList(_context.Purchases, "Id", "PurchaseNumber", pi.PurchaseId);
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "Id", "Name", pi.ProductId);
            return View(pi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PurchaseItem purchaseItem)
        {
            if (id != purchaseItem.Id) return NotFound();
            if (ModelState.IsValid)
            {
                purchaseItem.Amount = purchaseItem.Quantity * purchaseItem.UnitPrice;
                _context.Update(purchaseItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Purchase item updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["PurchaseId"] = new SelectList(_context.Purchases, "Id", "PurchaseNumber", purchaseItem.PurchaseId);
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "Id", "Name", purchaseItem.ProductId);
            return View(purchaseItem);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var pi = await _context.PurchaseItems.Include(pi => pi.Purchase).Include(pi => pi.Product).FirstOrDefaultAsync(m => m.Id == id);
            return pi == null ? NotFound() : View(pi);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var pi = await _context.PurchaseItems.FindAsync(id);
            if (pi != null)
            {
                _context.PurchaseItems.Remove(pi);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Purchase item deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
