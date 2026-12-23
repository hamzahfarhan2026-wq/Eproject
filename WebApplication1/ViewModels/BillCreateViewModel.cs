using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    /// <summary>
    /// ViewModel for creating a new bill.
    /// </summary>
    public class BillCreateViewModel
    {
        [Required]
        [StringLength(30)]
        [Display(Name = "Bill Number")]
        public string BillNumber { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        [Display(Name = "Discount")]
        public int? DiscountId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Bill Date")]
        public DateTime BillDate { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(30);

        [StringLength(500)]
        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        public List<CustomerLookupViewModel> Customers { get; set; } = new();
        public List<DiscountLookupViewModel> Discounts { get; set; } = new();
    }

    public class DiscountLookupViewModel
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
