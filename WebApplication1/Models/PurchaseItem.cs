using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class PurchaseItem
    {
        [Key]
        [Column("PurchaseItemId")]
        public Guid Id { get; set; }

        [Required]
        [Column("PurchaseId")]
        public Guid PurchaseId { get; set; }

        [Required]
        [Column("ProductId")]
        public Guid ProductId { get; set; }

        [Column("Quantity")]
        public int Quantity { get; set; }

        [Column("UnitCost")]
        public decimal UnitPrice { get; set; }

        [Column("LineTotal")]
        public decimal Amount { get; set; }

        [ForeignKey(nameof(PurchaseId))]
        public virtual Purchase Purchase { get; set; } = null!;

        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; } = null!;
    }
}
