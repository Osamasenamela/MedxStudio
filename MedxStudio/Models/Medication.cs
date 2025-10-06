using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    [Table("Medications")]
    public class Medication
    {
        [Key]
        public int MedicationID { get; set; }

        [Required, StringLength(100)]
        public string MedicationName { get; set; }

        [StringLength(100)]
        public string GenericName { get; set; }

        [StringLength(50)]
        public string Dosage { get; set; }

        [StringLength(20)]
        public string Unit { get; set; }

        [StringLength(50)]
        public string MedicationType { get; set; }

        [StringLength(100)]
        public string Manufacturer { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual ICollection<PatientPrescription> Prescriptions { get; set; }
    }
}
