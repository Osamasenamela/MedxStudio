using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class PatientAllergy
    {
        [Key]
        public int PatientAllergyID { get; set; }
        public int PatientID { get; set; }
        public int AllergyID { get; set; }
        public string Severity { get; set; }
        public string Notes { get; set; }
        public DateTime? DiagnosedDate { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public Patient Patient { get; set; }
        public Allergy Allergy { get; set; }
    }
}
