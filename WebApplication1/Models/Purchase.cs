using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Purchase
    {
        [Key]
        [Column("PurchaseId")]
        public Guid Id { get; set; }

        [NotMapped]
        public string PurchaseNumber { get; set; } = string.Empty;

        [Required]
        [Column("VendorId")]
        public Guid VendorId { get; set; }

        [Column("PurchaseDate")]
        public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;

        [Column("TotalAmount")]
        public decimal TotalAmount { get; set; }

        [StringLength(30)]
        [Column("Status")]
        public string? Status { get; set; }

        [StringLength(500)]
        [Column("Notes")]
        public string? Notes { get; set; }

        [Column("PurchasedByEmployeeId")]
        public Guid? PurchasedByEmployeeId { get; set; }

        [ForeignKey(nameof(VendorId))]
        public virtual Vendor Vendor { get; set; } = null!;

        public virtual ICollection<PurchaseItem> PurchaseItems { get; set; } = new List<PurchaseItem>();
    }
}
