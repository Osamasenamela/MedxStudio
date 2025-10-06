using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.PatientCare
{
    public class RecordTreatmentViewModel
    {
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public string PatientName { get; set; }

        [Required]
        [Display(Name = "Treatment Type")]
        public string TreatmentType { get; set; }

        [Required]
        [Display(Name = "Treatment Description")]
        public string TreatmentDescription { get; set; }

        public string Notes { get; set; }
    }
}
