namespace MedxStudio.Models.DTO
{
    public class PatientAdmissionRequest
    {
        public string PatientNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string EmergencyContactName { get; set; }
        public string EmergencyContactPhone { get; set; }
        public string BloodType { get; set; }
        public int BedID { get; set; }
        public int AdmittingDoctorID { get; set; }
        public string AdmissionReason { get; set; }
        public string AdmissionType { get; set; }
        public int WardAdminID { get; set; }
    }
}
