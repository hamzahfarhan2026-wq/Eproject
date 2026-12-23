using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    /// <summary>
    /// ViewModel for displaying and editing a service plan.
    /// </summary>
    public class ServicePlanViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Plan Name")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Connection Type")]
        public int ConnectionTypeId { get; set; }

        [StringLength(500)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required]
        [Range(1, 10000)]
        [Display(Name = "Speed (Mbps)")]
        public int SpeedMbps { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        public string? ConnectionTypeName { get; set; }

        public List<ConnectionTypeLookupViewModel> ConnectionTypes { get; set; } = new();
    }
}
