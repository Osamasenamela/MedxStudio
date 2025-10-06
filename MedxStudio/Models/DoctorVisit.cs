using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class DoctorVisit
    {
        [Key]   
        public int VisitID { get; set; }
        public int? VisitScheduleID { get; set; }
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public int DoctorID { get; set; }
        public DateTime VisitDate { get; set; } = DateTime.Now;
        public int? VisitDuration { get; set; }
        public string VisitNotes { get; set; }
        public string Diagnosis { get; set; }
        public string TreatmentPlan { get; set; }
        public bool FollowUpRequired { get; set; } = false;
        public DateTime? FollowUpDate { get; set; }

        // Navigation properties
        public DoctorVisitSchedule VisitSchedule { get; set; }
        public Patient Patient { get; set; }
        public PatientAdmission Admission { get; set; }
        public Employee Doctor { get; set; }
    }
}
