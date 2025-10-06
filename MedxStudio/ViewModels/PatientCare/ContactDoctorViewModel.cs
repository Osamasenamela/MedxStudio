using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.PatientCare
{
    public class ContactDoctorViewModel
    {
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }

        [Display(Name = "Patient Name")]
        public required string PatientName { get; set; }

        [Required(ErrorMessage = "Please select a doctor")]
        [Display(Name = "Doctor")]
        public int DoctorID { get; set; }

        [Required(ErrorMessage = "Subject is required")]
        [StringLength(200, ErrorMessage = "Subject cannot be longer than 200 characters")]
        [Display(Name = "Subject")]
        public required string Subject { get; set; }

        [Required(ErrorMessage = "Message is required")]
        [StringLength(1000, ErrorMessage = "Message cannot be longer than 1000 characters")]
        [Display(Name = "Message")]
        public required string Message { get; set; }

        [Required]
        [Display(Name = "Priority")]
        public string Priority { get; set; } = "Medium";

        // For the dropdown
        public List<SelectListItem> AvailableDoctors { get; set; } = new List<SelectListItem>();
    }
}
