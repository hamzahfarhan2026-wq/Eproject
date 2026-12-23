using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class ServiceArea
    {
        [Key]
        [Column("ServiceAreaId")]
        public Guid Id { get; set; }

        [Required]
        [StringLength(150)]
        [Column("AreaName")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column("CityId")]
        public Guid CityId { get; set; }

        [NotMapped]
        public string? Description { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        [ForeignKey(nameof(CityId))]
        public virtual City City { get; set; } = null!;

        public virtual ICollection<RetailShop> RetailShops { get; set; } = new List<RetailShop>();
        public virtual ICollection<CustomerConnection> CustomerConnections { get; set; } = new List<CustomerConnection>();
    }
}
