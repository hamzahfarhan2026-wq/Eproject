using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class TechnicalWorkOrder
    {
        [Key]
        [Column("TechnicalWorkOrderId")]
        public Guid Id { get; set; }

        [NotMapped]
        public string WorkOrderNumber { get; set; } = string.Empty;

        [Required]
        [Column("ConnectionOrderId")]
        public Guid ConnectionOrderId { get; set; }

        [Column("AssignedToEmployeeId")]
        public Guid? AssignedEmployeeId { get; set; }

        [Column("CreatedByEmployeeId")]
        public Guid? CreatedByEmployeeId { get; set; }

        [Required]
        [StringLength(40)]
        [Column("Status")]
        public string Status { get; set; } = "Pending";

        [StringLength(1000)]
        [Column("Remarks")]
        public string? Description { get; set; }

        [Column("ScheduledAt")]
        public DateTime ScheduledDate { get; set; } = DateTime.UtcNow;

        [Column("CompletedAt")]
        public DateTime? CompletedDate { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(ConnectionOrderId))]
        public virtual ConnectionOrder ConnectionOrder { get; set; } = null!;

        [ForeignKey(nameof(AssignedEmployeeId))]
        public virtual Employee? AssignedEmployee { get; set; }
    }
}
