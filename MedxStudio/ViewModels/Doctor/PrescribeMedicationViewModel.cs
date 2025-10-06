using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.Doctor
{
    public class PrescribeMedicationViewModel
    {
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public string PatientName { get; set; }

        [Required]
        [Display(Name = "Medication")]
        public int MedicationID { get; set; }

        [Required]
        public string Dosage { get; set; }

        [Required]
        public string Frequency { get; set; }

        [Required]
        public string Duration { get; set; }

        [Display(Name = "Is Scheduled")]
        public bool IsScheduled { get; set; } = true;

        [DataType(DataType.DateTime)]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; } = DateTime.Now;

        public string Instructions { get; set; }

        public List<SelectListItem> AvailableMedications { get; set; } = new();
    }
}
