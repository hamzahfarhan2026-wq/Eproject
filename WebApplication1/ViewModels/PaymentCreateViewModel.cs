using System.ComponentModel.DataAnnotations;
using WebApplication1.Models.Enums;

namespace WebApplication1.ViewModels
{
    /// <summary>
    /// ViewModel for recording a payment against a bill.
    /// </summary>
    public class PaymentCreateViewModel
    {
        [Required]
        [Display(Name = "Bill")]
        public int BillId { get; set; }

        [Required]
        [Display(Name = "Payment Method")]
        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

        [Required]
        [Range(0.01, double.MaxValue)]
        [DataType(DataType.Currency)]
        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Payment Date")]
        public DateTime PaymentDate { get; set; } = DateTime.Today;

        [StringLength(100)]
        [Display(Name = "Transaction Reference")]
        public string? TransactionReference { get; set; }

        [StringLength(500)]
        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        public string? BillNumber { get; set; }
        public string? CustomerName { get; set; }
        [DataType(DataType.Currency)]
        public decimal BillTotalAmount { get; set; }
    }
}
