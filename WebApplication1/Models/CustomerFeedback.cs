using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class CustomerFeedback
    {
        [Key]
        [Column("CustomerFeedbackId")]
        public Guid Id { get; set; }

        [Required]
        [Column("CustomerId")]
        public Guid CustomerId { get; set; }

        [Column("CustomerConnectionId")]
        public Guid? CustomerConnectionId { get; set; }

        [Column("Rating")]
        public byte Rating { get; set; }

        [StringLength(2000)]
        [Column("Comments")]
        public string? Comments { get; set; }

        [NotMapped]
        public bool IsResolved { get; set; }

        [Column("CreatedAt")]
        public DateTime FeedbackDate { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = null!;
    }
}
