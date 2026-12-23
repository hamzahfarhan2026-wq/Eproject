using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class ConnectionType
    {
        [Key]
        [Column("ConnectionTypeId")]
        public Guid Id { get; set; }

        [Required]
        [StringLength(60)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        public virtual ICollection<ServicePlan> ServicePlans { get; set; } = new List<ServicePlan>();
        public virtual ICollection<ConnectionOrder> ConnectionOrders { get; set; } = new List<ConnectionOrder>();
    }
}
