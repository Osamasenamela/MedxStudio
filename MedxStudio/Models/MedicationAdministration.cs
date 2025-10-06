using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class MedicationAdministration
    {
        [Key]
        public int AdministrationID { get; set; }
        public int PrescriptionID { get; set; }
        public int PatientID { get; set; }
        public int AdministeredByID { get; set; }
        public DateTime? ScheduledTime { get; set; }
        public DateTime ActualTime { get; set; } = DateTime.Now;
        public string DosageGiven { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }

        // Navigation properties
        public PatientPrescription Prescription { get; set; }
        public Patient Patient { get; set; }
        public Employee AdministeredBy { get; set; }
    }
}
