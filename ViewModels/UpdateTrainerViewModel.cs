using System.ComponentModel.DataAnnotations;
using GymSystem.Models;

namespace GymSystem.ViewModels
{
    public class UpdateTrainerViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Email must be between 5 and 100 characters")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be a valid Egyptian number")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Specialty is required")]
        public Specialty Specialty { get; set; }

        [Required(ErrorMessage = "Building number is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Letters, numbers and spaces only")]
        [Display(Name = "Building No.")]
        public string BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 30 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Letters, numbers and spaces only")]
        public string Street { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "City must be between 2 and 30 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Letters, numbers and spaces only")]
        public string City { get; set; }
    }
}
