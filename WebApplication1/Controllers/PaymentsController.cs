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
    public class PaymentsController : Controller
    {
        private readonly NexusDbContext _context;

        public PaymentsController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, DateTime? dateFilter, int page = 1)
        {
            ViewData["ActiveController"] = "Payments";
            ViewData["DateFilter"] = dateFilter;
            var query = _context.Payments.Include(p => p.Bill).ThenInclude(b => b.Customer).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(p => p.TransactionReference.Contains(searchString) || p.Bill.BillNumber.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }
            if (dateFilter.HasValue)
            {
                query = query.Where(p => p.PaymentDate.Date == dateFilter.Value.Date);
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(p => p.PaymentDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["BillId"] = new SelectList(_context.Bills.Where(b => b.Status != "Paid" && b.Status != "Cancelled"), "Id", "BillNumber");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Payment payment)
        {
            if (ModelState.IsValid)
            {
                var bill = await _context.Bills.FindAsync(payment.BillId);
                if (bill == null)
                {
                    ModelState.AddModelError(string.Empty, "Bill not found.");
                }
                else
                {
                    payment.PaymentDate = DateTime.UtcNow;
                    _context.Add(payment);
                    await _context.SaveChangesAsync();

                    // Update bill status based on payments
                    var totalPaid = await _context.Payments.Where(p => p.BillId == bill.Id && p.Status == "Completed").SumAsync(p => (decimal?)p.Amount) ?? 0;
                    if (totalPaid >= bill.TotalAmount)
                    {
                        bill.Status = "Paid";
                    }
                    else if (totalPaid > 0)
                    {
                        bill.Status = "Issued"; // partially paid
                    }
                    _context.Update(bill);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Payment recorded successfully.";
                    return RedirectToAction(nameof(Index));
                }
            }
            ViewData["BillId"] = new SelectList(_context.Bills.Where(b => b.Status != "Paid" && b.Status != "Cancelled"), "Id", "BillNumber", payment.BillId);
            return View(payment);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var p = await _context.Payments.Include(p => p.Bill).ThenInclude(b => b.Customer).FirstOrDefaultAsync(m => m.Id == id);
            return p == null ? NotFound() : View(p);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var p = await _context.Payments.FindAsync(id);
            if (p == null) return NotFound();
            ViewData["BillId"] = new SelectList(_context.Bills, "Id", "BillNumber", p.BillId);
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Payment payment)
        {
            if (id != payment.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(payment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Payment updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["BillId"] = new SelectList(_context.Bills, "Id", "BillNumber", payment.BillId);
            return View(payment);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var p = await _context.Payments.Include(p => p.Bill).ThenInclude(b => b.Customer).FirstOrDefaultAsync(m => m.Id == id);
            return p == null ? NotFound() : View(p);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var p = await _context.Payments.FindAsync(id);
            if (p != null)
            {
                _context.Payments.Remove(p);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Payment deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
