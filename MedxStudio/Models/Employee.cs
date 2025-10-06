using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }
        public int UserID { get; set; }

        [Required, StringLength(20)]
        public string EmployeeNumber { get; set; }

        [StringLength(100)]
        public string Department { get; set; }

        [StringLength(100)]
        public string Position { get; set; }

        [StringLength(50)]
        public string? LicenseNumber { get; set; }

        public DateTime? HireDate { get; set; }
        public decimal? Salary { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public User User { get; set; }
    }
}
