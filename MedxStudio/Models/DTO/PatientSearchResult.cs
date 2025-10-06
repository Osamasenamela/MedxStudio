namespace MedxStudio.Models.DTO
{
    public class PatientSearchResult
    {
        public int PatientID { get; set; }
        public string PatientNumber { get; set; }
        public string PatientName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public string Status { get; set; }
        public string BedNumber { get; set; }
        public string WardName { get; set; }
    }
}
