using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class CustomerQueriesController : Controller
    {
        private readonly NexusDbContext _context;

        public CustomerQueriesController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            ViewData["ActiveController"] = "CustomerQueries";
            var query = _context.CustomerQueries.Include(cq => cq.Customer).Include(cq => cq.AssignedEmployee).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(cq => cq.Subject.Contains(searchString) || cq.Description.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(cq => cq.QueryDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName");
            ViewData["AssignedEmployeeId"] = new SelectList(_context.Employees.Where(e => e.Status == "Active"), "Id", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerQuery customerQuery)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customerQuery);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer query created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", customerQuery.CustomerId);
            ViewData["AssignedEmployeeId"] = new SelectList(_context.Employees.Where(e => e.Status == "Active"), "Id", "FullName", customerQuery.AssignedEmployeeId);
            return View(customerQuery);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var cq = await _context.CustomerQueries.Include(cq => cq.Customer).Include(cq => cq.AssignedEmployee).FirstOrDefaultAsync(m => m.Id == id);
            return cq == null ? NotFound() : View(cq);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var cq = await _context.CustomerQueries.FindAsync(id);
            if (cq == null) return NotFound();
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", cq.CustomerId);
            ViewData["AssignedEmployeeId"] = new SelectList(_context.Employees.Where(e => e.Status == "Active"), "Id", "FullName", cq.AssignedEmployeeId);
            return View(cq);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CustomerQuery customerQuery)
        {
            if (id != customerQuery.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(customerQuery);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer query updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", customerQuery.CustomerId);
            ViewData["AssignedEmployeeId"] = new SelectList(_context.Employees.Where(e => e.Status == "Active"), "Id", "FullName", customerQuery.AssignedEmployeeId);
            return View(customerQuery);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var cq = await _context.CustomerQueries.Include(cq => cq.Customer).FirstOrDefaultAsync(m => m.Id == id);
            return cq == null ? NotFound() : View(cq);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var cq = await _context.CustomerQueries.FindAsync(id);
            if (cq != null)
            {
                _context.CustomerQueries.Remove(cq);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer query deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
