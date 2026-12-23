using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class ConnectionTypesController : Controller
    {
        private readonly NexusDbContext _context;

        public ConnectionTypesController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            ViewData["ActiveController"] = "ConnectionTypes";
            var query = _context.ConnectionTypes.AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(c => c.Name.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderBy(c => c.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ConnectionType connectionType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(connectionType);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Connection type created successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(connectionType);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var ct = await _context.ConnectionTypes.FirstOrDefaultAsync(m => m.Id == id);
            return ct == null ? NotFound() : View(ct);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var ct = await _context.ConnectionTypes.FindAsync(id);
            return ct == null ? NotFound() : View(ct);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ConnectionType connectionType)
        {
            if (id != connectionType.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(connectionType);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Connection type updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            return View(connectionType);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var ct = await _context.ConnectionTypes.FirstOrDefaultAsync(m => m.Id == id);
            return ct == null ? NotFound() : View(ct);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var ct = await _context.ConnectionTypes.FindAsync(id);
            if (ct != null)
            {
                _context.ConnectionTypes.Remove(ct);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Connection type deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
