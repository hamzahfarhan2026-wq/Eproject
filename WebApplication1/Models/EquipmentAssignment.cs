using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class EquipmentAssignment
    {
        [Key]
        [Column("EquipmentAssignmentId")]
        public Guid Id { get; set; }

        [Required]
        [Column("CustomerConnectionId")]
        public Guid CustomerConnectionId { get; set; }

        [Required]
        [Column("ProductId")]
        public Guid ProductId { get; set; }

        [Column("AssignedByEmployeeId")]
        public Guid? AssignedByEmployeeId { get; set; }

        [Column("Quantity")]
        public int Quantity { get; set; } = 1;

        [Column("AssignedAt")]
        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

        [Column("ReturnedAt")]
        public DateTime? ReturnDate { get; set; }

        [StringLength(30)]
        [Column("Status")]
        public string Status { get; set; } = "Active";

        [NotMapped]
        public string? Notes { get; set; }

        [ForeignKey(nameof(CustomerConnectionId))]
        public virtual CustomerConnection CustomerConnection { get; set; } = null!;

        [ForeignKey(nameof(ProductId))]
        public virtual Product Product { get; set; } = null!;
    }
}
