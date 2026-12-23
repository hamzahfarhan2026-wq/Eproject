using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Vendor
    {
        [Key]
        [Column("VendorId")]
        public Guid Id { get; set; }

        [NotMapped]
        public string VendorCode { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        [Column("VendorName")]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        [Column("Address")]
        public string? Address { get; set; }

        [StringLength(256)]
        [EmailAddress]
        [Column("Email")]
        public string? Email { get; set; }

        [StringLength(30)]
        [Column("Phone")]
        public string? Phone { get; set; }

        [StringLength(120)]
        [Column("ContactPerson")]
        public string? ContactPerson { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    }
}
