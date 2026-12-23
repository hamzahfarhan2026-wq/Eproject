using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WebApplication1.Models.Identity;

namespace WebApplication1.Models
{
    public class Employee
    {
        [Key]
        [Column("EmployeeId")]
        public Guid Id { get; set; }

        [Required]
        [StringLength(30)]
        [Column("EmployeeCode")]
        public string EmployeeCode { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        [Column("FullName")]
        public string FullName { get; set; } = string.Empty;

        [NotMapped]
        public string FirstName { get; set; } = string.Empty;

        [NotMapped]
        public string LastName { get; set; } = string.Empty;

        [NotMapped]
        public string Status { get; set; } = "Active";

        [Required]
        [EmailAddress]
        [StringLength(256)]
        [Column("Email")]
        public string Email { get; set; } = string.Empty;

        [StringLength(30)]
        [Column("Phone")]
        public string? Phone { get; set; }

        [StringLength(80)]
        [Column("Department")]
        public string? Department { get; set; }

        [StringLength(100)]
        [Column("Designation")]
        public string? Designation { get; set; }

        [NotMapped]
        public decimal Salary { get; set; }

        [NotMapped]
        public Guid? RetailShopId { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        [Column("UserId")]
        public Guid? UserId { get; set; }

        [Column("CreatedAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? ApplicationUser { get; set; }

        [NotMapped]
        public virtual RetailShop? RetailShop { get; set; }

        public virtual ICollection<TechnicalWorkOrder> AssignedWorkOrders { get; set; } = new List<TechnicalWorkOrder>();
        public virtual ICollection<ConnectionHistory> ConnectionHistories { get; set; } = new List<ConnectionHistory>();
        public virtual ICollection<CustomerQuery> AssignedQueries { get; set; } = new List<CustomerQuery>();
    }
}
