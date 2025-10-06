using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.Doctor
{
    public class InstructDischargeViewModel
    {
        public int AdmissionID { get; set; }
        public string PatientName { get; set; }
        public DateTime AdmissionDate { get; set; }

        [Required]
        [Display(Name = "Discharge Instructions")]
        public string DischargeInstructions { get; set; }
    }
}
