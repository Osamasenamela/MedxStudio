using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class Bed
    {
        [Key]   
        public int BedID { get; set; }

        [Required, StringLength(20)]
        public string BedNumber { get; set; }

        public int WardID { get; set; }

        [StringLength(50)]
        public string BedType { get; set; }

        public bool IsOccupied { get; set; } = false;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public Ward Ward { get; set; }
        public ICollection<PatientAdmission> Admissions { get; set; }
    }
}
