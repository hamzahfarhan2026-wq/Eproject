using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    /// <summary>
    /// ViewModel for creating a new connection order.
    /// </summary>
    public class ConnectionOrderCreateViewModel
    {
        [Required]
        [StringLength(30)]
        [Display(Name = "Order Number")]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        [Required]
        [Display(Name = "Service Plan")]
        public int ServicePlanId { get; set; }

        [Display(Name = "Connection Type")]
        public int? ConnectionTypeId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Required Date")]
        public DateTime? RequiredDate { get; set; }

        [StringLength(1000)]
        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        public List<CustomerLookupViewModel> Customers { get; set; } = new();
        public List<ServicePlanLookupViewModel> ServicePlans { get; set; } = new();
        public List<ConnectionTypeLookupViewModel> ConnectionTypes { get; set; } = new();
    }

    public class CustomerLookupViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string CustomerCode { get; set; } = string.Empty;
    }

    public class ServicePlanLookupViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ConnectionTypeName { get; set; } = string.Empty;
    }

    public class ConnectionTypeLookupViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
