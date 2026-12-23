using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class CustomerFeedbackController : Controller
    {
        private readonly NexusDbContext _context;

        public CustomerFeedbackController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(int page = 1)
        {
            ViewData["ActiveController"] = "CustomerFeedback";
            var query = _context.CustomerFeedback.Include(cf => cf.Customer).AsQueryable();
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(cf => cf.FeedbackDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerFeedback customerFeedback)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customerFeedback);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer feedback created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", customerFeedback.CustomerId);
            return View(customerFeedback);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var cf = await _context.CustomerFeedback.Include(cf => cf.Customer).FirstOrDefaultAsync(m => m.Id == id);
            return cf == null ? NotFound() : View(cf);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var cf = await _context.CustomerFeedback.FindAsync(id);
            if (cf == null) return NotFound();
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", cf.CustomerId);
            return View(cf);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CustomerFeedback customerFeedback)
        {
            if (id != customerFeedback.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(customerFeedback);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer feedback updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", customerFeedback.CustomerId);
            return View(customerFeedback);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var cf = await _context.CustomerFeedback.Include(cf => cf.Customer).FirstOrDefaultAsync(m => m.Id == id);
            return cf == null ? NotFound() : View(cf);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var cf = await _context.CustomerFeedback.FindAsync(id);
            if (cf != null)
            {
                _context.CustomerFeedback.Remove(cf);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer feedback deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
