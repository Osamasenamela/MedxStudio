using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class NurseDoctorCommunication
    {
        [Key]
        public int CommunicationID { get; set; }
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public int NurseID { get; set; }
        public int DoctorID { get; set; }
        public DateTime CommunicationDate { get; set; } = DateTime.Now;
        public string Subject { get; set; }
        public string Message { get; set; }
        public string Priority { get; set; } = "Normal";
        public string Status { get; set; } = "Sent";
        public string ResponseMessage { get; set; }
        public DateTime? ResponseDate { get; set; }

        // Navigation properties
        public Patient Patient { get; set; }
        public PatientAdmission Admission { get; set; }
        public Employee Nurse { get; set; }
        public Employee Doctor { get; set; }
    }
}
