using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.Doctor
{
    public class RecordVisitViewModel
    {
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public int? VisitScheduleID { get; set; }
        public string PatientName { get; set; }

        [Required]
        [Display(Name = "Visit Notes")]
        public string VisitNotes { get; set; }

        public string Diagnosis { get; set; }

        [Display(Name = "Treatment Plan")]
        public string TreatmentPlan { get; set; }

        [Display(Name = "Follow-up Required")]
        public bool FollowUpRequired { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Follow-up Date")]
        public DateTime? FollowUpDate { get; set; }
    }
}
