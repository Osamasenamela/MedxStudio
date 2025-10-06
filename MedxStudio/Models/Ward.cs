using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class Ward
    {
        [Key]
        public int WardID { get; set; }

        [Required, StringLength(100)]
        public string WardName { get; set; }

        [StringLength(50)]
        public string WardType { get; set; }

        public int Capacity { get; set; }
        public int? FloorNumber { get; set; }
        public int? WardAdminID { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public Employee WardAdmin { get; set; }
        public ICollection<Bed> Beds { get; set; }
        public ICollection<PatientAdmission> Admissions { get; set; }
    }
}
