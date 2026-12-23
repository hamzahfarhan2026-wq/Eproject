using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployeesController : Controller
    {
        private readonly NexusDbContext _context;

        public EmployeesController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            ViewData["ActiveController"] = "Employees";
            var query = _context.Employees.Include(e => e.RetailShop).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(e => e.FirstName.Contains(searchString) || e.LastName.Contains(searchString) || e.EmployeeCode.Contains(searchString) || e.Email.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderBy(e => e.LastName).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["RetailShopId"] = new SelectList(_context.RetailShops, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["RetailShopId"] = new SelectList(_context.RetailShops, "Id", "Name", employee.RetailShopId);
            return View(employee);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var e = await _context.Employees.Include(e => e.RetailShop).FirstOrDefaultAsync(m => m.Id == id);
            return e == null ? NotFound() : View(e);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var e = await _context.Employees.FindAsync(id);
            if (e == null) return NotFound();
            ViewData["RetailShopId"] = new SelectList(_context.RetailShops, "Id", "Name", e.RetailShopId);
            return View(e);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Employee employee)
        {
            if (id != employee.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(employee);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["RetailShopId"] = new SelectList(_context.RetailShops, "Id", "Name", employee.RetailShopId);
            return View(employee);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var e = await _context.Employees.Include(e => e.RetailShop).FirstOrDefaultAsync(m => m.Id == id);
            return e == null ? NotFound() : View(e);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var e = await _context.Employees.FindAsync(id);
            if (e != null)
            {
                _context.Employees.Remove(e);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
