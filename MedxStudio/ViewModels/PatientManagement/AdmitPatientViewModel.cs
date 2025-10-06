using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.PatientManagement
{
    public class AdmitPatientViewModel
    {
        [Required]
        [Display(Name = "Patient Number")]
        public string PatientNumber { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string Gender { get; set; }

        [Phone]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        [Display(Name = "Emergency Contact Name")]
        public string EmergencyContactName { get; set; }

        [Display(Name = "Emergency Contact Phone")]
        public string EmergencyContactPhone { get; set; }

        [Display(Name = "Blood Type")]
        public string BloodType { get; set; }

        [Required]
        [Display(Name = "Bed")]
        public int BedID { get; set; }

        [Required]
        [Display(Name = "Admitting Doctor")]
        public int AdmittingDoctorID { get; set; }

        [Required]
        [Display(Name = "Admission Reason")]
        public string AdmissionReason { get; set; }

        [Required]
        [Display(Name = "Admission Type")]
        public string AdmissionType { get; set; }

        public List<SelectListItem> AvailableBeds { get; set; } = new();
        public List<SelectListItem> AvailableDoctors { get; set; } = new();
    }
}
