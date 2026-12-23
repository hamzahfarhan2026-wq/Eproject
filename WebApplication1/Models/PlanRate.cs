using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class PlanRate
    {
        [Key]
        [Column("PlanRateId")]
        public Guid Id { get; set; }

        [Required]
        [Column("ServicePlanId")]
        public Guid ServicePlanId { get; set; }

        [Column("MonthlyPrice")]
        public decimal RateAmount { get; set; }

        [Column("EffectiveFrom")]
        public DateTime StartDate { get; set; } = DateTime.UtcNow;

        [Column("EffectiveTo")]
        public DateTime? EndDate { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(ServicePlanId))]
        public virtual ServicePlan ServicePlan { get; set; } = null!;
    }
}
