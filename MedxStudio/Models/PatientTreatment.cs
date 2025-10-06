using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class PatientTreatment
    {
        [Key]   
        public int TreatmentID { get; set; }
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public string TreatmentType { get; set; }
        public string TreatmentDescription { get; set; }
        public int PerformedByID { get; set; }
        public DateTime TreatmentDate { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Completed";
        public string Notes { get; set; }

        // Navigation properties
        public Patient Patient { get; set; }
        public PatientAdmission Admission { get; set; }
        public Employee PerformedBy { get; set; }
    }
}
