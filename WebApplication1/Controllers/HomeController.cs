using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly NexusDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(NexusDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["ActiveController"] = "Home";

            var vm = new DashboardViewModel
            {
                TotalCustomers = await _context.Customers.CountAsync(),
                TotalEmployees = await _context.Employees.CountAsync(),
                TotalServicePlans = await _context.ServicePlans.CountAsync(),
                TotalConnectionOrders = await _context.ConnectionOrders.CountAsync(),
                PendingOrders = await _context.ConnectionOrders.CountAsync(co => co.Status == "Pending"),
                ActiveConnections = await _context.CustomerConnections.CountAsync(cc => cc.Status == "Active"),
                TotalBills = await _context.Bills.CountAsync(),
                PendingPayments = await _context.Bills.CountAsync(b => b.Status == "Issued" || b.Status == "Overdue"),
                TotalRevenue = await _context.Payments.Where(p => p.Status == "Completed").SumAsync(p => (decimal?)p.Amount) ?? 0,
                TotalOutstanding = await _context.Bills.Where(b => b.Status != "Paid").SumAsync(b => (decimal?)b.TotalAmount) ?? 0,
                TotalPendingQueries = await _context.CustomerQueries.CountAsync(cq => cq.Status == "Pending"),
                TotalCompletedWorkOrders = await _context.TechnicalWorkOrders.CountAsync(tw => tw.Status == "Completed"),
                TotalWorkOrders = await _context.TechnicalWorkOrders.CountAsync()
            };

            // Recent Connection Orders
            vm.RecentConnectionOrders = await _context.ConnectionOrders
                .Include(co => co.Customer)
                .Include(co => co.ServicePlan)
                .OrderByDescending(co => co.OrderDate)
                .Take(5)
                .Select(co => new RecentConnectionOrderViewModel
                {
                    Id = (Guid)co.Id,
                    OrderNumber = co.OrderNumber,
                    CustomerName = co.Customer.FullName,
                    ServicePlanName = co.ServicePlan.Name,
                    Status = co.Status.ToString(),
                    OrderDate = co.OrderDate
                })
                .ToListAsync();

            // Recent Bills
            vm.RecentBills = await _context.Bills
                .Include(b => b.Customer)
                .OrderByDescending(b => b.BillDate)
                .Take(5)
                .Select(b => new RecentBillViewModel
                {
                    Id = (Guid)b.Id,
                    BillNumber = b.BillNumber,
                    CustomerName = b.Customer.FullName,
                    TotalAmount = b.TotalAmount,
                    Status = b.Status.ToString(),
                    DueDate = b.DueDate
                })
                .ToListAsync();

            // Recent Work Orders
            vm.RecentWorkOrders = await _context.TechnicalWorkOrders
                .Include(tw => tw.ConnectionOrder)
                    .ThenInclude(co => co.Customer)
                .Include(tw => tw.AssignedEmployee)
                .OrderByDescending(tw => tw.ScheduledDate)
                .Take(5)
                .Select(tw => new RecentWorkOrderViewModel
                {
                    Id = (Guid)tw.Id,
                    WorkOrderNumber = tw.WorkOrderNumber,
                    CustomerName = tw.ConnectionOrder != null && tw.ConnectionOrder.Customer != null ? tw.ConnectionOrder.Customer.FullName : "N/A",
                    EmployeeName = tw.AssignedEmployee != null ? tw.AssignedEmployee.FullName : "Unassigned",
                    Status = tw.Status.ToString(),
                    ScheduledDate = tw.ScheduledDate
                })
                .ToListAsync();

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnly()
        {
            return View();
        }

        [Authorize(Roles = "Accounts")]
        public IActionResult AccountsOnly()
        {
            return View();
        }

        [Authorize(Roles = "Technical")]
        public IActionResult TechnicalOnly()
        {
            return View();
        }

        [Authorize(Roles = "RetailEmployee")]
        public IActionResult RetailOnly()
        {
            return View();
        }

        [Authorize(Roles = "Customer")]
        public IActionResult CustomerOnly()
        {
            return View();
        }

        [Authorize]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
