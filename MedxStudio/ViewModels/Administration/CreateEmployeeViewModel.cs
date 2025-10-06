using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.Administration
{
    public class CreateEmployeeViewModel
    {
        [Required]
        [StringLength(50)]
        [Display(Name = "Username")]
        public required string Username { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6)]
        [Display(Name = "Password")]
        public required string Password { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public required string Email { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "First Name")]
        public required string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public required string LastName { get; set; }

        [Phone]
        [Display(Name = "Phone Number")]
        public required string PhoneNumber { get; set; }

        [Required]
        [Display(Name = "Role")]
        public required string RoleName { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Employee Number")]
        public required string EmployeeNumber { get; set; }

        [StringLength(100)]
        [Display(Name = "Department")]
        public required string Department { get; set; }

        [StringLength(100)]
        [Display(Name = "Position")]
        public required string Position { get; set; }

        [StringLength(50)]
        [Display(Name = "License Number")]
        public required string LicenseNumber { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Hire Date")]
        public DateTime? HireDate { get; set; }

        [DataType(DataType.Currency)]
        [Display(Name = "Salary")]
        public decimal? Salary { get; set; }

        public List<SelectListItem> AvailableRoles { get; set; } = new();
    }
}
