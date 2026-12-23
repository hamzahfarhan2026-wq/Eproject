using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Discount
    {
        [Key]
        [Column("DiscountId")]
        public Guid Id { get; set; }

        [NotMapped]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        [Column("DiscountName")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Column("DiscountType")]
        public string DiscountType { get; set; } = "Percentage";

        [Column("DiscountValue")]
        public decimal Amount { get; set; }

        [Column("StartDate")]
        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        [Column("EndDate")]
        public DateTime? EndDate { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;
    }
}
