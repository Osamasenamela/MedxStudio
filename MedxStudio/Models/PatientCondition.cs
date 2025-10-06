using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class PatientCondition
    {
        [Key]
        public int PatientConditionID { get; set; }
        public int PatientID { get; set; }
        public int ConditionID { get; set; }
        public DateTime? DiagnosedDate { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public Patient Patient { get; set; }
        public MedicalCondition Condition { get; set; }
    }
}
