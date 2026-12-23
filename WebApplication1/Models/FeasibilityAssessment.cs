using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class FeasibilityAssessment
    {
        [Key]
        [Column("FeasibilityAssessmentId")]
        public Guid Id { get; set; }

        [Required]
        [Column("ConnectionOrderId")]
        public Guid ConnectionOrderId { get; set; }

        [Required]
        [StringLength(30)]
        [Column("Result")]
        public string Status { get; set; } = "Pending";

        [NotMapped]
        public string? AssessorName { get; set; }

        [NotMapped]
        public bool IsFeasible { get; set; }

        [Column("AssessmentDate")]
        public DateTime AssessmentDate { get; set; } = DateTime.UtcNow;

        [StringLength(1000)]
        [Column("Remarks")]
        public string? Remarks { get; set; }

        [ForeignKey(nameof(ConnectionOrderId))]
        public virtual ConnectionOrder ConnectionOrder { get; set; } = null!;
    }
}
