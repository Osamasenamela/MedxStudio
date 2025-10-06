using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.PatientManagement
{
    public class DischargePatientViewModel
    {
        public int AdmissionID { get; set; }
        public string PatientName { get; set; }
        public DateTime AdmissionDate { get; set; }
        public string BedNumber { get; set; }
        public string WardName { get; set; }

        [Required]
        [Display(Name = "Discharge Instructions")]
        public string DischargeInstructions { get; set; }
    }
}
