using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class CustomerDocument
    {
        [Key]
        [Column("CustomerDocumentId")]
        public Guid Id { get; set; }

        [Required]
        [Column("CustomerId")]
        public Guid CustomerId { get; set; }

        [Required]
        [StringLength(80)]
        [Column("DocumentType")]
        public string DocumentType { get; set; } = string.Empty;

        [NotMapped]
        public string DocumentNumber { get; set; } = string.Empty;

        [StringLength(255)]
        [Column("FileName")]
        public string? FileName { get; set; }

        [StringLength(500)]
        [Column("FilePath")]
        public string? FilePath { get; set; }

        [Column("UploadedAt")]
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

        [Column("VerifiedByEmployeeId")]
        public Guid? VerifiedByEmployeeId { get; set; }

        [Column("VerifiedAt")]
        public DateTime? VerifiedAt { get; set; }

        [StringLength(30)]
        [Column("Status")]
        public string Status { get; set; } = "Pending";

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = null!;
    }
}
