using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin,Accounts")]
    public class BillsController : Controller
    {
        private readonly NexusDbContext _context;

        public BillsController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, string? statusFilter, int page = 1)
        {
            ViewData["ActiveController"] = "Bills";
            ViewData["StatusFilter"] = statusFilter;
            var query = _context.Bills.Include(b => b.Customer).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(b => b.BillNumber.Contains(searchString) || b.Customer.FullName.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }
            if (!string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(b => b.Status == statusFilter);
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(b => b.BillDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            ViewData["Statuses"] = new List<string> { "Draft", "Issued", "Paid", "Overdue", "Cancelled" };
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName");
            ViewData["DiscountId"] = new SelectList(_context.Discounts.Where(d => d.IsActive), "Id", "Code");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Bill bill)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bill);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Bill created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", bill.CustomerId);
            ViewData["DiscountId"] = new SelectList(_context.Discounts.Where(d => d.IsActive), "Id", "Code", bill.DiscountId);
            return View(bill);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var b = await _context.Bills.Include(b => b.Customer).Include(b => b.BillItems).ThenInclude(bi => bi.Product).Include(b => b.Payments).FirstOrDefaultAsync(m => m.Id == id);
            return b == null ? NotFound() : View(b);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var b = await _context.Bills.FindAsync(id);
            if (b == null) return NotFound();
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", b.CustomerId);
            ViewData["DiscountId"] = new SelectList(_context.Discounts.Where(d => d.IsActive), "Id", "Code", b.DiscountId);
            return View(b);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Bill bill)
        {
            if (id != bill.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(bill);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Bill updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", bill.CustomerId);
            ViewData["DiscountId"] = new SelectList(_context.Discounts.Where(d => d.IsActive), "Id", "Code", bill.DiscountId);
            return View(bill);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var b = await _context.Bills.Include(b => b.Customer).FirstOrDefaultAsync(m => m.Id == id);
            return b == null ? NotFound() : View(b);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var b = await _context.Bills.FindAsync(id);
            if (b != null)
            {
                _context.Bills.Remove(b);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Bill deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
