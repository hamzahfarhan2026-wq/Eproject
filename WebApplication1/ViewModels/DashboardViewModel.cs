using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalCustomers { get; set; }
        public int TotalEmployees { get; set; }
        public int TotalServicePlans { get; set; }
        public int TotalConnectionOrders { get; set; }
        public int PendingOrders { get; set; }
        public int ActiveConnections { get; set; }
        public int TotalBills { get; set; }
        public int PendingPayments { get; set; }
        [DataType(DataType.Currency)]
        public decimal TotalRevenue { get; set; }
        [DataType(DataType.Currency)]
        public decimal TotalOutstanding { get; set; }
        public int TotalPendingQueries { get; set; }
        public int TotalWorkOrders { get; set; }
        public int TotalCompletedWorkOrders { get; set; }

        public List<RecentConnectionOrderViewModel> RecentConnectionOrders { get; set; } = new();
        public List<RecentBillViewModel> RecentBills { get; set; } = new();
        public List<RecentWorkOrderViewModel> RecentWorkOrders { get; set; } = new();
    }

    public class RecentConnectionOrderViewModel
    {
        public Guid Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string ServicePlanName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
    }

    public class RecentBillViewModel
    {
        public Guid Id { get; set; }
        public string BillNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        [DataType(DataType.Currency)]
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
    }

    public class RecentWorkOrderViewModel
    {
        public Guid Id { get; set; }
        public string WorkOrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
    }

    }
