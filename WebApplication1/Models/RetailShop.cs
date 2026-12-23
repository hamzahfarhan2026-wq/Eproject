using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class RetailShop
    {
        [Key]
        [Column("RetailShopId")]
        public Guid Id { get; set; }

        [NotMapped]
        public string ShopCode { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        [Column("ShopName")]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        [Column("Address")]
        public string? Address { get; set; }

        [StringLength(30)]
        [Column("Phone")]
        public string? Phone { get; set; }

        [Column("ServiceAreaId")]
        public Guid ServiceAreaId { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        [ForeignKey(nameof(ServiceAreaId))]
        public virtual ServiceArea ServiceArea { get; set; } = null!;

        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
