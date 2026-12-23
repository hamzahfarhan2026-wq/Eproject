using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    /// <summary>
    /// ViewModel for creating a new customer.
    /// </summary>
    public class CustomerCreateViewModel
    {
        [Required]
        [StringLength(20)]
        [Display(Name = "Customer Code")]
        public string CustomerCode { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Phone]
        [Display(Name = "Phone")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Address")]
        public string? Address { get; set; }

        [Display(Name = "City")]
        public int? CityId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        public List<CityViewModel> Cities { get; set; } = new();
    }

    public class CityViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
