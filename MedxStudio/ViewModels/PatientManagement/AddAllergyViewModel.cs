using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.PatientManagement
{
    public class AddAllergyViewModel
    {
        public int PatientID { get; set; }
        public string PatientName { get; set; }

        [Required]
        [Display(Name = "Allergy")]
        public int AllergyID { get; set; }

        [Required]
        public string Severity { get; set; }

        public string Notes { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Diagnosed Date")]
        public DateTime? DiagnosedDate { get; set; }

        public List<SelectListItem> AvailableAllergies { get; set; } = new();
    }
}
