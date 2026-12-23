using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class City
    {
        [Key]
        [Column("CityId")]
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        [Column("CityName")]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        [Column("Province")]
        public string? Region { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        [NotMapped]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<ServiceArea> ServiceAreas { get; set; } = new List<ServiceArea>();
        public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}
