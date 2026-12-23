using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin,RetailEmployee")]
    public class CustomerDocumentsController : Controller
    {
        private readonly NexusDbContext _context;

        public CustomerDocumentsController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(int page = 1)
        {
            ViewData["ActiveController"] = "CustomerDocuments";
            var query = _context.CustomerDocuments.Include(cd => cd.Customer).AsQueryable();
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(cd => cd.UploadDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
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
        public async Task<IActionResult> Create(CustomerDocument customerDocument)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customerDocument);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer document created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", customerDocument.CustomerId);
            return View(customerDocument);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var cd = await _context.CustomerDocuments.Include(cd => cd.Customer).FirstOrDefaultAsync(m => m.Id == id);
            return cd == null ? NotFound() : View(cd);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var cd = await _context.CustomerDocuments.FindAsync(id);
            if (cd == null) return NotFound();
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", cd.CustomerId);
            return View(cd);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CustomerDocument customerDocument)
        {
            if (id != customerDocument.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(customerDocument);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer document updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", customerDocument.CustomerId);
            return View(customerDocument);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var cd = await _context.CustomerDocuments.Include(cd => cd.Customer).FirstOrDefaultAsync(m => m.Id == id);
            return cd == null ? NotFound() : View(cd);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var cd = await _context.CustomerDocuments.FindAsync(id);
            if (cd != null)
            {
                _context.CustomerDocuments.Remove(cd);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer document deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
