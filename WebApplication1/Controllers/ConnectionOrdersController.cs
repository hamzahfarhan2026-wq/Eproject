using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin,RetailEmployee")]
    public class ConnectionOrdersController : Controller
    {
        private readonly NexusDbContext _context;

        public ConnectionOrdersController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, string? statusFilter, int page = 1)
        {
            ViewData["ActiveController"] = "ConnectionOrders";
            ViewData["StatusFilter"] = statusFilter;
            var query = _context.ConnectionOrders.Include(co => co.Customer).Include(co => co.ServicePlan).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(co => co.OrderNumber.Contains(searchString) || co.Customer.FullName.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }
            if (!string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(co => co.Status == statusFilter);
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(co => co.OrderDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            ViewData["Statuses"] = new List<string> { "Pending", "Approved", "Rejected", "Completed", "Cancelled" };
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName");
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans.Where(sp => sp.IsActive).OrderBy(sp => sp.Name), "Id", "Name");
            ViewData["ConnectionTypeId"] = new SelectList(_context.ConnectionTypes.Where(ct => ct.IsActive).OrderBy(ct => ct.Name), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ConnectionOrder connectionOrder)
        {
            if (ModelState.IsValid)
            {
                connectionOrder.OrderDate = DateTime.UtcNow;
                _context.Add(connectionOrder);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Connection order created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", connectionOrder.CustomerId);
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans.Where(sp => sp.IsActive).OrderBy(sp => sp.Name), "Id", "Name", connectionOrder.ServicePlanId);
            ViewData["ConnectionTypeId"] = new SelectList(_context.ConnectionTypes.Where(ct => ct.IsActive).OrderBy(ct => ct.Name), "Id", "Name", connectionOrder.ConnectionTypeId);
            return View(connectionOrder);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var co = await _context.ConnectionOrders.Include(co => co.Customer).Include(co => co.ServicePlan).FirstOrDefaultAsync(m => m.Id == id);
            return co == null ? NotFound() : View(co);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var co = await _context.ConnectionOrders.FindAsync(id);
            if (co == null) return NotFound();
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", co.CustomerId);
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans.Where(sp => sp.IsActive).OrderBy(sp => sp.Name), "Id", "Name", co.ServicePlanId);
            ViewData["ConnectionTypeId"] = new SelectList(_context.ConnectionTypes.Where(ct => ct.IsActive).OrderBy(ct => ct.Name), "Id", "Name", co.ConnectionTypeId);
            return View(co);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ConnectionOrder connectionOrder)
        {
            if (id != connectionOrder.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(connectionOrder);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Connection order updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers.OrderBy(c => c.LastName), "Id", "FullName", connectionOrder.CustomerId);
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans.Where(sp => sp.IsActive).OrderBy(sp => sp.Name), "Id", "Name", connectionOrder.ServicePlanId);
            ViewData["ConnectionTypeId"] = new SelectList(_context.ConnectionTypes.Where(ct => ct.IsActive).OrderBy(ct => ct.Name), "Id", "Name", connectionOrder.ConnectionTypeId);
            return View(connectionOrder);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var co = await _context.ConnectionOrders.Include(co => co.Customer).Include(co => co.ServicePlan).FirstOrDefaultAsync(m => m.Id == id);
            return co == null ? NotFound() : View(co);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var co = await _context.ConnectionOrders.FindAsync(id);
            if (co != null)
            {
                _context.ConnectionOrders.Remove(co);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Connection order deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
