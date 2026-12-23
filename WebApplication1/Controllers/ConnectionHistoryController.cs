using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class ConnectionHistoryController : Controller
    {
        private readonly NexusDbContext _context;

        public ConnectionHistoryController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(int page = 1)
        {
            ViewData["ActiveController"] = "ConnectionHistory";
            var query = _context.ConnectionHistories.Include(ch => ch.CustomerConnection).Include(ch => ch.ChangedByEmployee).AsQueryable();
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(ch => ch.ChangedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var ch = await _context.ConnectionHistories.Include(ch => ch.CustomerConnection).Include(ch => ch.ChangedByEmployee).FirstOrDefaultAsync(m => m.Id == id);
            return ch == null ? NotFound() : View(ch);
        }

        [Authorize(Roles = "Admin,Technical")]
        public IActionResult Create()
        {
            ViewData["CustomerConnectionId"] = new SelectList(_context.CustomerConnections, "Id", "ConnectionNumber");
            ViewData["ChangedByEmployeeId"] = new SelectList(_context.Employees, "Id", "FullName");
            return View();
        }

        [Authorize(Roles = "Admin,Technical")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ConnectionHistory connectionHistory)
        {
            if (ModelState.IsValid)
            {
                _context.Add(connectionHistory);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Connection history created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerConnectionId"] = new SelectList(_context.CustomerConnections, "Id", "ConnectionNumber", connectionHistory.CustomerConnectionId);
            ViewData["ChangedByEmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", connectionHistory.ChangedByEmployeeId);
            return View(connectionHistory);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var ch = await _context.ConnectionHistories.FindAsync(id);
            if (ch == null) return NotFound();
            ViewData["CustomerConnectionId"] = new SelectList(_context.CustomerConnections, "Id", "ConnectionNumber", ch.CustomerConnectionId);
            ViewData["ChangedByEmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", ch.ChangedByEmployeeId);
            return View(ch);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ConnectionHistory connectionHistory)
        {
            if (id != connectionHistory.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(connectionHistory);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Connection history updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerConnectionId"] = new SelectList(_context.CustomerConnections, "Id", "ConnectionNumber", connectionHistory.CustomerConnectionId);
            ViewData["ChangedByEmployeeId"] = new SelectList(_context.Employees, "Id", "FullName", connectionHistory.ChangedByEmployeeId);
            return View(connectionHistory);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var ch = await _context.ConnectionHistories.Include(ch => ch.CustomerConnection).FirstOrDefaultAsync(m => m.Id == id);
            return ch == null ? NotFound() : View(ch);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var ch = await _context.ConnectionHistories.FindAsync(id);
            if (ch != null)
            {
                _context.ConnectionHistories.Remove(ch);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Connection history deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
