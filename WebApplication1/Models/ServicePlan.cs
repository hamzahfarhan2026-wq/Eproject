using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class ServicePlan
    {
        [Key]
        [Column("ServicePlanId")]
        public Guid Id { get; set; }

        [Required]
        [StringLength(120)]
        [Column("PlanName")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column("ConnectionTypeId")]
        public Guid ConnectionTypeId { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [NotMapped]
        public int SpeedMbps { get; set; }

        [Column("MonthlyPrice")]
        public decimal MonthlyPrice { get; set; }

        [StringLength(80)]
        [Column("DataLimit")]
        public string? DataLimit { get; set; }

        [StringLength(80)]
        [Column("Speed")]
        public string? Speed { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(ConnectionTypeId))]
        public virtual ConnectionType ConnectionType { get; set; } = null!;

        public virtual ICollection<PlanRate> PlanRates { get; set; } = new List<PlanRate>();
        public virtual ICollection<ConnectionOrder> ConnectionOrders { get; set; } = new List<ConnectionOrder>();
        public virtual ICollection<CustomerConnection> CustomerConnections { get; set; } = new List<CustomerConnection>();
    }
}
