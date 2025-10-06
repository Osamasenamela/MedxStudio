using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class PatientAdmission
    {
        [Key]
        public int AdmissionID { get; set; }
        public int PatientID { get; set; }
        public int BedID { get; set; }
        public int WardID { get; set; }
        public int AdmittingDoctorID { get; set; }
        public DateTime AdmissionDate { get; set; } = DateTime.Now;
        public DateTime? DischargeDate { get; set; }
        public string AdmissionReason { get; set; }
        public string AdmissionType { get; set; }
        public string Status { get; set; } = "Active";
        public string? DischargeInstructions { get; set; }
        public int? WardAdminID { get; set; }

        // Navigation properties
        public Patient Patient { get; set; }
        public Bed Bed { get; set; }
        public Ward Ward { get; set; }
        public Employee AdmittingDoctor { get; set; }
        public Employee WardAdmin { get; set; }
        public ICollection<PatientVital> Vitals { get; set; }
        public ICollection<PatientTreatment> Treatments { get; set; }
        public ICollection<PatientPrescription> Prescriptions { get; set; }

    }
}
