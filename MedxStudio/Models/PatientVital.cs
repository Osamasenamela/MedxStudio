using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class PatientVital
    {
        [Key]   
        public int VitalID { get; set; }
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public int RecordedByID { get; set; }
        public DateTime RecordedDate { get; set; } = DateTime.Now;
        public int? BloodPressureSystolic { get; set; }
        public int? BloodPressureDiastolic { get; set; }
        public decimal? Temperature { get; set; }
        public int? HeartRate { get; set; }
        public int? RespiratoryRate { get; set; }
        public decimal? OxygenSaturation { get; set; }
        public decimal? BloodSugar { get; set; }
        public decimal? Weight { get; set; }
        public decimal? Height { get; set; }
        public string Notes { get; set; }

        // Navigation properties
        public Patient Patient { get; set; }
        public PatientAdmission Admission { get; set; }
        public Employee RecordedBy { get; set; }
    }
}
