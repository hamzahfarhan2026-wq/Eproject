using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Product
    {
        [Key]
        [Column("ProductId")]
        public Guid Id { get; set; }

        [StringLength(60)]
        [Column("SKU")]
        public string? ProductCode { get; set; }

        [Required]
        [StringLength(150)]
        [Column("ProductName")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Column("UnitPrice")]
        public decimal Price { get; set; }

        [Column("QuantityInStock")]
        public int StockQuantity { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        public virtual ICollection<PurchaseItem> PurchaseItems { get; set; } = new List<PurchaseItem>();
        public virtual ICollection<BillItem> BillItems { get; set; } = new List<BillItem>();
        public virtual ICollection<EquipmentAssignment> EquipmentAssignments { get; set; } = new List<EquipmentAssignment>();
    }
}
