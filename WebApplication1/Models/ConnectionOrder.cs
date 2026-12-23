using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class ConnectionOrder
    {
        [Key]
        [Column("ConnectionOrderId")]
        public Guid Id { get; set; }

        [NotMapped]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        [Column("CustomerId")]
        public Guid CustomerId { get; set; }

        [Required]
        [Column("ServicePlanId")]
        public Guid ServicePlanId { get; set; }

        [Column("RetailShopId")]
        public Guid? RetailShopId { get; set; }

        [Column("CreatedByEmployeeId")]
        public Guid? CreatedByEmployeeId { get; set; }

        [Required]
        [StringLength(300)]
        [Column("InstallationAddress")]
        public string InstallationAddress { get; set; } = string.Empty;

        [Column("OrderDate")]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Column("PreferredInstallationDate")]
        public DateTime? RequiredDate { get; set; }

        [Required]
        [StringLength(40)]
        [Column("Status")]
        public string Status { get; set; } = "Pending";

        [StringLength(1000)]
        [Column("Notes")]
        public string? Notes { get; set; }

        [NotMapped]
        public Guid? ConnectionTypeId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey(nameof(ServicePlanId))]
        public virtual ServicePlan ServicePlan { get; set; } = null!;

        public virtual FeasibilityAssessment? FeasibilityAssessment { get; set; }
        public virtual TechnicalWorkOrder? TechnicalWorkOrder { get; set; }
        public virtual CustomerConnection? CustomerConnection { get; set; }
    }
}
