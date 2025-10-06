using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.PatientCare
{
    public class AdministerMedicationViewModel
    {
        public int PrescriptionID { get; set; }
        public string PatientName { get; set; }
        public string MedicationName { get; set; }
        public string PrescribedDosage { get; set; }

        [Required]
        [Display(Name = "Dosage Given")]
        public string DosageGiven { get; set; }

        [Required]
        public string Status { get; set; } = "Given";

        public string Notes { get; set; }
    }
}
