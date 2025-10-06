using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required, StringLength(50)]
        public string? Username { get; set; }

        [Required, StringLength(255)]
        public string? PasswordHash { get; set; }

        [EmailAddress, StringLength(100)]
        public string? Email { get; set; }

        [Required, StringLength(50)]
        public string FirstName { get; set; }

        [Required, StringLength(50)]
        public string LastName { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        public int RoleID { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? LastLoginDate { get; set; }

        // Navigation properties
        public UserRole Role { get; set; }
        public Employee Employee { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}
