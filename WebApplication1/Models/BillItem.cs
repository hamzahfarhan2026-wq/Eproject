using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class BillItem
    {
        [Key]
        [Column("BillItemId")]
        public Guid Id { get; set; }

        [Required]
        [Column("BillId")]
        public Guid BillId { get; set; }

        [StringLength(250)]
        [Column("Description")]
        public string Description { get; set; } = string.Empty;

        [Column("Quantity")]
        public int Quantity { get; set; }

        [Column("UnitPrice")]
        public decimal UnitPrice { get; set; }

        [Column("LineTotal")]
        public decimal Amount { get; set; }

        [ForeignKey(nameof(BillId))]
        public virtual Bill Bill { get; set; } = null!;

        [NotMapped]
        public Guid? ProductId { get; set; }

        [NotMapped]
        public virtual Product? Product { get; set; }
    }
}
