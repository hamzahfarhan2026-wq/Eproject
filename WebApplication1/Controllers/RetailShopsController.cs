using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class RetailShopsController : Controller
    {
        private readonly NexusDbContext _context;

        public RetailShopsController(NexusDbContext context) => _context = context;

        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            ViewData["ActiveController"] = "RetailShops";
            var query = _context.RetailShops.Include(r => r.ServiceArea).AsQueryable();
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(r => r.Name.Contains(searchString) || r.ShopCode.Contains(searchString));
                ViewData["CurrentFilter"] = searchString;
            }
            int pageSize = 10;
            var count = await query.CountAsync();
            var items = await query.OrderBy(r => r.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewData["TotalPages"] = (int)Math.Ceiling((double)count / pageSize);
            ViewData["CurrentPage"] = page;
            return View(items);
        }

        public IActionResult Create()
        {
            ViewData["ServiceAreaId"] = new SelectList(_context.ServiceAreas, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RetailShop retailShop)
        {
            if (ModelState.IsValid)
            {
                _context.Add(retailShop);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Retail shop created successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["ServiceAreaId"] = new SelectList(_context.ServiceAreas, "Id", "Name", retailShop.ServiceAreaId);
            return View(retailShop);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var rs = await _context.RetailShops.Include(r => r.ServiceArea).FirstOrDefaultAsync(m => m.Id == id);
            return rs == null ? NotFound() : View(rs);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var rs = await _context.RetailShops.FindAsync(id);
            if (rs == null) return NotFound();
            ViewData["ServiceAreaId"] = new SelectList(_context.ServiceAreas, "Id", "Name", rs.ServiceAreaId);
            return View(rs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, RetailShop retailShop)
        {
            if (id != retailShop.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(retailShop);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Retail shop updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["ServiceAreaId"] = new SelectList(_context.ServiceAreas, "Id", "Name", retailShop.ServiceAreaId);
            return View(retailShop);
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var rs = await _context.RetailShops.Include(r => r.ServiceArea).FirstOrDefaultAsync(m => m.Id == id);
            return rs == null ? NotFound() : View(rs);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var rs = await _context.RetailShops.FindAsync(id);
            if (rs != null)
            {
                _context.RetailShops.Remove(rs);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Retail shop deleted successfully.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
