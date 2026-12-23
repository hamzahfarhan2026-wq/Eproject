using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin,Accounts")]
    public class BillItemsController : Controller
    {
        private readonly NexusDbContext _context;

        public BillItemsController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(int page = 1)
        {
            ViewData["ActiveController"] = "BillItems";
            var query = _context.BillItems.Include(bi => bi.Bill).AsQueryable();
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderBy(bi => bi.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["BillId"] = new SelectList(_context.Bills.Where(b => b.Status == "Draft"), "Id", "BillNumber");
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BillItem billItem)
        {
            if (ModelState.IsValid)
            {
                billItem.Amount = billItem.Quantity * billItem.UnitPrice;
                _context.Add(billItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Bill item created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["BillId"] = new SelectList(_context.Bills.Where(b => b.Status == "Draft"), "Id", "BillNumber", billItem.BillId);
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "Id", "Name", billItem.ProductId);
            return View(billItem);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var bi = await _context.BillItems.Include(bi => bi.Bill).FirstOrDefaultAsync(m => m.Id == id);
            return bi == null ? NotFound() : View(bi);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var bi = await _context.BillItems.FindAsync(id);
            if (bi == null) return NotFound();
            ViewData["BillId"] = new SelectList(_context.Bills.Where(b => b.Status == "Draft"), "Id", "BillNumber", bi.BillId);
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "Id", "Name", bi.ProductId);
            return View(bi);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, BillItem billItem)
        {
            if (id != billItem.Id) return NotFound();
            if (ModelState.IsValid)
            {
                billItem.Amount = billItem.Quantity * billItem.UnitPrice;
                _context.Update(billItem);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Bill item updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["BillId"] = new SelectList(_context.Bills.Where(b => b.Status == "Draft"), "Id", "BillNumber", billItem.BillId);
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "Id", "Name", billItem.ProductId);
            return View(billItem);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var bi = await _context.BillItems.Include(bi => bi.Bill).FirstOrDefaultAsync(m => m.Id == id);
            return bi == null ? NotFound() : View(bi);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var bi = await _context.BillItems.FindAsync(id);
            if (bi != null)
            {
                _context.BillItems.Remove(bi);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Bill item deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
