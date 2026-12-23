using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin,Technical")]
    public class CustomerConnectionsController : Controller
    {
        private readonly NexusDbContext _context;

        public CustomerConnectionsController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(int page = 1, string? statusFilter = null)
        {
            ViewData["ActiveController"] = "CustomerConnections";
            ViewData["StatusFilter"] = statusFilter;
            var query = _context.CustomerConnections.Include(cc => cc.Customer).Include(cc => cc.ServicePlan).AsQueryable();
            if (!string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(cc => cc.Status == statusFilter);
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(cc => cc.ConnectionDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            ViewData["Statuses"] = Enum.GetValues(typeof(ConnectionStatus)).Cast<ConnectionStatus>();
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName");
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans.Where(sp => sp.IsActive).OrderBy(sp => sp.Name), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerConnection customerConnection)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customerConnection);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer connection created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", customerConnection.CustomerId);
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans.Where(sp => sp.IsActive).OrderBy(sp => sp.Name), "Id", "Name", customerConnection.ServicePlanId);
            return View(customerConnection);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var cc = await _context.CustomerConnections.Include(cc => cc.Customer).Include(cc => cc.ServicePlan).FirstOrDefaultAsync(m => m.Id == id);
            return cc == null ? NotFound() : View(cc);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var cc = await _context.CustomerConnections.FindAsync(id);
            if (cc == null) return NotFound();
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", cc.CustomerId);
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans.Where(sp => sp.IsActive).OrderBy(sp => sp.Name), "Id", "Name", cc.ServicePlanId);
            return View(cc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, CustomerConnection customerConnection)
        {
            if (id != customerConnection.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(customerConnection);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer connection updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", customerConnection.CustomerId);
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans.Where(sp => sp.IsActive).OrderBy(sp => sp.Name), "Id", "Name", customerConnection.ServicePlanId);
            return View(customerConnection);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var cc = await _context.CustomerConnections.Include(cc => cc.Customer).Include(cc => cc.ServicePlan).FirstOrDefaultAsync(m => m.Id == id);
            return cc == null ? NotFound() : View(cc);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var cc = await _context.CustomerConnections.FindAsync(id);
            if (cc != null)
            {
                _context.CustomerConnections.Remove(cc);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Customer connection deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
