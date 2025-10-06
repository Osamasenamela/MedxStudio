using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class DoctorInstruction
    {
        [Key]
        public int InstructionID { get; set; }
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public int DoctorID { get; set; }
        public DateTime InstructionDate { get; set; } = DateTime.Now;
        public string InstructionType { get; set; }
        public string Instructions { get; set; }
        public string Priority { get; set; } = "Normal";
        public string Status { get; set; } = "Active";
        public int? CompletedByID { get; set; }
        public DateTime? CompletedDate { get; set; }

        // Navigation properties
        public Patient Patient { get; set; }
        public PatientAdmission Admission { get; set; }
        public Employee Doctor { get; set; }
        public Employee CompletedBy { get; set; }
    }
}
