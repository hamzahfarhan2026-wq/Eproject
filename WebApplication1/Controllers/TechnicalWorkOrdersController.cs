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
    public class TechnicalWorkOrdersController : Controller
    {
        private readonly NexusDbContext _context;

        public TechnicalWorkOrdersController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(int page = 1, string? statusFilter = null)
        {
            ViewData["ActiveController"] = "TechnicalWorkOrders";
            ViewData["StatusFilter"] = statusFilter;
            var query = _context.TechnicalWorkOrders.Include(t => t.ConnectionOrder).ThenInclude(co => co.Customer).Include(t => t.AssignedEmployee).AsQueryable();
            if (!string.IsNullOrEmpty(statusFilter))
            {
                query = query.Where(t => t.Status == statusFilter);
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(t => t.ScheduledDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            ViewData["Statuses"] = Enum.GetValues(typeof(WorkOrderStatus)).Cast<WorkOrderStatus>();
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["ConnectionOrderId"] = new SelectList(_context.ConnectionOrders.Where(co => co.FeasibilityAssessment != null && co.FeasibilityAssessment.Status == "Approved" && co.TechnicalWorkOrder == null), "Id", "OrderNumber");
            ViewData["AssignedEmployeeId"] = new SelectList(_context.Employees.Where(e => e.Status == "Active"), "Id", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TechnicalWorkOrder technicalWorkOrder)
        {
            if (ModelState.IsValid)
            {
                var co = await _context.ConnectionOrders.FindAsync(technicalWorkOrder.ConnectionOrderId);
                if (co == null || co.TechnicalWorkOrder != null)
                {
                    ModelState.AddModelError(string.Empty, "Connection order not found or already has a work order.");
                }
                else
                {
                    _context.Add(technicalWorkOrder);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Technical work order created successfully.";
                    return RedirectToAction(nameof(Index));
                }
            }
            ViewData["ConnectionOrderId"] = new SelectList(_context.ConnectionOrders.Where(co => co.FeasibilityAssessment != null && co.FeasibilityAssessment.Status == "Approved" && co.TechnicalWorkOrder == null), "Id", "OrderNumber", technicalWorkOrder.ConnectionOrderId);
            ViewData["AssignedEmployeeId"] = new SelectList(_context.Employees.Where(e => e.Status == "Active"), "Id", "FullName", technicalWorkOrder.AssignedEmployeeId);
            return View(technicalWorkOrder);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var tw = await _context.TechnicalWorkOrders.Include(t => t.ConnectionOrder).ThenInclude(co => co.Customer).Include(t => t.AssignedEmployee).FirstOrDefaultAsync(m => m.Id == id);
            return tw == null ? NotFound() : View(tw);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var tw = await _context.TechnicalWorkOrders.FindAsync(id);
            if (tw == null) return NotFound();
            ViewData["AssignedEmployeeId"] = new SelectList(_context.Employees.Where(e => e.Status == "Active"), "Id", "FullName", tw.AssignedEmployeeId);
            return View(tw);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, TechnicalWorkOrder technicalWorkOrder)
        {
            if (id != technicalWorkOrder.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(technicalWorkOrder);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Technical work order updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["AssignedEmployeeId"] = new SelectList(_context.Employees.Where(e => e.Status == "Active"), "Id", "FullName", technicalWorkOrder.AssignedEmployeeId);
            return View(technicalWorkOrder);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var tw = await _context.TechnicalWorkOrders.Include(t => t.ConnectionOrder).ThenInclude(co => co.Customer).FirstOrDefaultAsync(m => m.Id == id);
            return tw == null ? NotFound() : View(tw);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var tw = await _context.TechnicalWorkOrders.FindAsync(id);
            if (tw != null)
            {
                _context.TechnicalWorkOrders.Remove(tw);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Technical work order deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
