using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        [StringLength(250)]
        [Column("FullName")]
        public string? FullName { get; set; }

        public virtual ICollection<Customer> Customers { get; set; } = new List<Customer>();
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public virtual ICollection<TechnicalWorkOrder> AssignedWorkOrders { get; set; } = new List<TechnicalWorkOrder>();
        public virtual ICollection<CustomerQuery> Queries { get; set; } = new List<CustomerQuery>();
        public virtual ICollection<CustomerFeedback> Feedback { get; set; } = new List<CustomerFeedback>();
    }
}
