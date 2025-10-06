namespace MedxStudio.Models.DTO
{
    public class MedicationAdministrationRequest
    {
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public int MedicationID { get; set; }
        public string DosageGiven { get; set; }
        public int AdministeredByID { get; set; }
        public string Notes { get; set; }
        public int PrescribedByID { get; set; }
    }
}
