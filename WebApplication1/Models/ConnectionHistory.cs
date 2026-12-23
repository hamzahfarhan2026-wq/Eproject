using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class ConnectionHistory
    {
        [Key]
        [Column("ConnectionHistoryId")]
        public Guid Id { get; set; }

        [Required]
        [Column("CustomerConnectionId")]
        public Guid CustomerConnectionId { get; set; }

        [Column("ChangedAt")]
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

        [StringLength(30)]
        [Column("OldStatus")]
        public string? OldStatus { get; set; }

        [StringLength(30)]
        [Column("NewStatus")]
        public string NewStatus { get; set; } = string.Empty;

        [Column("ChangedByEmployeeId")]
        public Guid? ChangedByEmployeeId { get; set; }

        [StringLength(1000)]
        [Column("Remarks")]
        public string? Remarks { get; set; }

        [ForeignKey(nameof(CustomerConnectionId))]
        public virtual CustomerConnection CustomerConnection { get; set; } = null!;

        [ForeignKey(nameof(ChangedByEmployeeId))]
        public virtual Employee? ChangedByEmployee { get; set; }
    }
}
