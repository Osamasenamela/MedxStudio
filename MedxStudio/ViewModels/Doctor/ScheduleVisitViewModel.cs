using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.Doctor
{
    public class ScheduleVisitViewModel
    {
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public string PatientName { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Scheduled Date & Time")]
        public DateTime ScheduledDate { get; set; }

        [Display(Name = "Estimated Duration (minutes)")]
        public int EstimatedDuration { get; set; } = 30;

        [Display(Name = "Visit Type")]
        public string VisitType { get; set; } = "Routine";

        public string Notes { get; set; }
    }
}
