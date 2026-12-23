using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Bill
    {
        [Key]
        [Column("BillId")]
        public Guid Id { get; set; }

        [Required]
        [StringLength(40)]
        [Column("BillNumber")]
        public string BillNumber { get; set; } = string.Empty;

        [Required]
        [Column("CustomerId")]
        public Guid CustomerId { get; set; }

        [Column("IssueDate")]
        public DateTime BillDate { get; set; } = DateTime.UtcNow;

        [Column("DueDate")]
        public DateTime DueDate { get; set; }

        [Required]
        [StringLength(30)]
        [Column("Status")]
        public string Status { get; set; } = "Draft";

        [Column("SubTotal")]
        public decimal SubTotal { get; set; }

        [Column("TaxAmount")]
        public decimal TaxAmount { get; set; }

        [Column("TotalAmount")]
        public decimal TotalAmount { get; set; }

        [Column("DiscountAmount")]
        public decimal DiscountAmount { get; set; }

        [Column("PaidAmount")]
        public decimal PaidAmount { get; set; }

        [Column("BillingPeriodStart")]
        public DateTime BillingPeriodStart { get; set; }

        [Column("BillingPeriodEnd")]
        public DateTime BillingPeriodEnd { get; set; }

        [Column("CustomerConnectionId")]
        public Guid? CustomerConnectionId { get; set; }

        [NotMapped]
        public Guid? DiscountId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey(nameof(CustomerConnectionId))]
        public virtual CustomerConnection? CustomerConnection { get; set; }

        public virtual ICollection<BillItem> BillItems { get; set; } = new List<BillItem>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
