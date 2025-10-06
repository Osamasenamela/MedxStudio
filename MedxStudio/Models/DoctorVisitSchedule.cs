using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class DoctorVisitSchedule
    {
        [Key]   
        public int VisitScheduleID { get; set; }
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public int DoctorID { get; set; }
        public DateTime ScheduledDate { get; set; }
        public int? EstimatedDuration { get; set; }
        public string VisitType { get; set; }
        public string Status { get; set; } = "Scheduled";
        public DateTime? ActualStartTime { get; set; }
        public DateTime? ActualEndTime { get; set; }
        public string Notes { get; set; }
        public int? CreatedByID { get; set; }

        // Navigation properties
        public Patient Patient { get; set; }
        public PatientAdmission Admission { get; set; }
        public Employee Doctor { get; set; }
        public Employee CreatedBy { get; set; }
    }
}
