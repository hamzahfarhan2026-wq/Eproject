using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Payment
    {
        [Key]
        [Column("PaymentId")]
        public Guid Id { get; set; }

        [Required]
        [Column("BillId")]
        public Guid BillId { get; set; }

        [Column("Method")]
        public string PaymentMethod { get; set; } = "Cash";

        [Column("Status")]
        public string Status { get; set; } = "Pending";

        [Column("Amount")]
        public decimal Amount { get; set; }

        [Column("PaymentDate")]
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        [Column("ReferenceNumber")]
        public string? TransactionReference { get; set; }

        [StringLength(500)]
        [Column("Notes")]
        public string? Notes { get; set; }

        [Column("ReceivedByEmployeeId")]
        public Guid? ReceivedByEmployeeId { get; set; }

        [ForeignKey(nameof(BillId))]
        public virtual Bill Bill { get; set; } = null!;
    }
}
