using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin,Technical")]
    public class EquipmentAssignmentsController : Controller
    {
        private readonly NexusDbContext _context;

        public EquipmentAssignmentsController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(int page = 1)
        {
            ViewData["ActiveController"] = "EquipmentAssignments";
            var query = _context.EquipmentAssignments.Include(e => e.CustomerConnection).Include(e => e.Product).AsQueryable();
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(e => e.AssignedDate).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["CustomerConnectionId"] = new SelectList(_context.CustomerConnections.Where(cc => cc.Status == "Active"), "Id", "ConnectionNumber");
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EquipmentAssignment equipmentAssignment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(equipmentAssignment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Equipment assignment created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerConnectionId"] = new SelectList(_context.CustomerConnections.Where(cc => cc.Status == "Active"), "Id", "ConnectionNumber", equipmentAssignment.CustomerConnectionId);
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "Id", "Name", equipmentAssignment.ProductId);
            return View(equipmentAssignment);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var ea = await _context.EquipmentAssignments.Include(e => e.CustomerConnection).Include(e => e.Product).FirstOrDefaultAsync(m => m.Id == id);
            return ea == null ? NotFound() : View(ea);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var ea = await _context.EquipmentAssignments.FindAsync(id);
            if (ea == null) return NotFound();
            ViewData["CustomerConnectionId"] = new SelectList(_context.CustomerConnections.Where(cc => cc.Status == "Active"), "Id", "ConnectionNumber", ea.CustomerConnectionId);
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "Id", "Name", ea.ProductId);
            return View(ea);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, EquipmentAssignment equipmentAssignment)
        {
            if (id != equipmentAssignment.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(equipmentAssignment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Equipment assignment updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerConnectionId"] = new SelectList(_context.CustomerConnections.Where(cc => cc.Status == "Active"), "Id", "ConnectionNumber", equipmentAssignment.CustomerConnectionId);
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "Id", "Name", equipmentAssignment.ProductId);
            return View(equipmentAssignment);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var ea = await _context.EquipmentAssignments.Include(e => e.CustomerConnection).Include(e => e.Product).FirstOrDefaultAsync(m => m.Id == id);
            return ea == null ? NotFound() : View(ea);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var ea = await _context.EquipmentAssignments.FindAsync(id);
            if (ea != null)
            {
                _context.EquipmentAssignments.Remove(ea);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Equipment assignment deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
