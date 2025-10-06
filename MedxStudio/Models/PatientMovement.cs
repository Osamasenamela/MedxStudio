using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class PatientMovement
    {
        [Key]
        public int MovementID { get; set; }
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public int? FromWardID { get; set; }
        public int? ToWardID { get; set; }
        public int? FromBedID { get; set; }
        public int? ToBedID { get; set; }
        public string MovementType { get; set; }
        public DateTime MovementDate { get; set; } = DateTime.Now;
        public string Reason { get; set; }
        public int? AuthorizedByID { get; set; }

        // Navigation properties
        public Patient Patient { get; set; }
        public PatientAdmission Admission { get; set; }
        public Ward FromWard { get; set; }
        public Ward ToWard { get; set; }
        public Bed FromBed { get; set; }
        public Bed ToBed { get; set; }
        public Employee AuthorizedBy { get; set; }
    }
}
