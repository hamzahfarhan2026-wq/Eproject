using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplication1.Models.Identity;

namespace WebApplication1.Models
{
    public class Customer
    {
        [Key]
        [Column("CustomerId")]
        public Guid Id { get; set; }

        [Required]
        [Column("FullName")]
        [StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [NotMapped]
        public string CustomerCode { get; set; } = string.Empty;

        [NotMapped]
        public string FirstName { get; set; } = string.Empty;

        [NotMapped]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        [Column("Email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        [Column("Phone")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(20)]
        [Column("CNIC")]
        public string? CNIC { get; set; }

        [StringLength(300)]
        [Column("Address")]
        public string? Address { get; set; }

        [Column("CityId")]
        public Guid? CityId { get; set; }

        [Column("ServiceAreaId")]
        public Guid? ServiceAreaId { get; set; }

        [Column("UserId")]
        public Guid? UserId { get; set; }

        [Column("RegisteredByEmployeeId")]
        public Guid? RegisteredByEmployeeId { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        [ForeignKey(nameof(CityId))]
        public virtual City? City { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? ApplicationUser { get; set; }

        public virtual ICollection<ConnectionOrder> ConnectionOrders { get; set; } = new List<ConnectionOrder>();
        public virtual ICollection<CustomerConnection> CustomerConnections { get; set; } = new List<CustomerConnection>();
        public virtual ICollection<Bill> Bills { get; set; } = new List<Bill>();
        public virtual ICollection<CustomerDocument> Documents { get; set; } = new List<CustomerDocument>();
        public virtual ICollection<CustomerFeedback> Feedback { get; set; } = new List<CustomerFeedback>();
        public virtual ICollection<CustomerQuery> Queries { get; set; } = new List<CustomerQuery>();
    }
}
