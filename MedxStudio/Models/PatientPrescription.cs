using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class PatientPrescription
    {
        [Key]   
        public int PrescriptionID { get; set; }
        public int PatientID { get; set; }
        public int? AdmissionID { get; set; }
        public int MedicationID { get; set; }
        public int PrescribedByID { get; set; }
        public DateTime PrescribedDate { get; set; } = DateTime.Now;
        public string Dosage { get; set; }
        public string Frequency { get; set; }
        public string Duration { get; set; }
        public bool IsScheduled { get; set; } = false;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Instructions { get; set; }
        public string Status { get; set; } = "Active";

        // Navigation properties
        public Patient Patient { get; set; }
        public PatientAdmission? Admission { get; set; }
        public Medication Medication { get; set; }
        public Employee PrescribedBy { get; set; }
        public ICollection<MedicationAdministration> Administrations { get; set; }
    }
}
