using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class CustomerConnection
    {
        [Key]
        [Column("CustomerConnectionId")]
        public Guid Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column("ConnectionNumber")]
        public string ConnectionNumber { get; set; } = string.Empty;

        [Required]
        [Column("CustomerId")]
        public Guid CustomerId { get; set; }

        [Required]
        [Column("ServicePlanId")]
        public Guid ServicePlanId { get; set; }

        [Required]
        [StringLength(30)]
        [Column("Status")]
        public string Status { get; set; } = "Pending";

        [Column("ActivatedAt")]
        public DateTime ConnectionDate { get; set; } = DateTime.UtcNow;

        [Column("DisconnectedAt")]
        public DateTime? DisconnectionDate { get; set; }

        [NotMapped]
        public string? Notes { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey(nameof(ServicePlanId))]
        public virtual ServicePlan ServicePlan { get; set; } = null!;

        public virtual ICollection<EquipmentAssignment> EquipmentAssignments { get; set; } = new List<EquipmentAssignment>();
        public virtual ICollection<Bill> Bills { get; set; } = new List<Bill>();
        public virtual ICollection<ConnectionHistory> ConnectionHistories { get; set; } = new List<ConnectionHistory>();
    }
}
