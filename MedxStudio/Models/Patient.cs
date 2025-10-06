using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class Patient
    {
        [Key]
        public int PatientID { get; set; }

        [Required, StringLength(20)]
        public string PatientNumber { get; set; }

        [Required, StringLength(50)]
        public string FirstName { get; set; }

        [Required, StringLength(50)]
        public string LastName { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [StringLength(10)]
        public string Gender { get; set; }

        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [EmailAddress, StringLength(100)]
        public string? Email { get; set; }

        [StringLength(255)]
        public string Address { get; set; }

        [StringLength(100)]
        public string EmergencyContactName { get; set; }

        [StringLength(20)]
        public string EmergencyContactPhone { get; set; }

        [StringLength(5)]
        public string BloodType { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<PatientAdmission> Admissions { get; set; }
        public ICollection<PatientAllergy> Allergies { get; set; }
        public ICollection<PatientCondition> Conditions { get; set; }

        public string FullName => $"{FirstName} {LastName}";
        public int Age => DateTime.Now.Year - DateOfBirth.Year;
    }
}
