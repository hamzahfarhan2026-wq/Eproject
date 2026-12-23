using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class CustomerQuery
    {
        [Key]
        [Column("CustomerQueryId")]
        public Guid Id { get; set; }

        [Required]
        [Column("CustomerId")]
        public Guid CustomerId { get; set; }

        [Required]
        [StringLength(150)]
        [Column("Subject")]
        public string Subject { get; set; } = string.Empty;

        [StringLength(3000)]
        [Column("Message")]
        public string? Description { get; set; }

        [Column("CreatedAt")]
        public DateTime QueryDate { get; set; } = DateTime.UtcNow;

        [StringLength(30)]
        [Column("Status")]
        public string? Status { get; set; }

        [Column("AssignedToEmployeeId")]
        public Guid? AssignedEmployeeId { get; set; }

        [Column("ResolvedAt")]
        public DateTime? ResolvedDate { get; set; }

        [StringLength(2000)]
        [Column("ResolutionNotes")]
        public string? ResolutionNotes { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey(nameof(AssignedEmployeeId))]
        public virtual Employee? AssignedEmployee { get; set; }
    }
}
