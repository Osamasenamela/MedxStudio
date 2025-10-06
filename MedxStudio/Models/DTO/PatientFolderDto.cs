namespace MedxStudio.Models.DTO
{
    public class PatientFolderDto
    {
        public Patient Patient { get; set; }
        public PatientAdmission CurrentAdmission { get; set; }
        public List<PatientAllergy> Allergies { get; set; }
        public List<PatientCondition> Conditions { get; set; }
        public List<PatientVital> RecentVitals { get; set; }
        public List<PatientTreatment> RecentTreatments { get; set; }
        public List<PatientPrescription> ActivePrescriptions { get; set; }
        public List<DoctorInstruction> PendingInstructions { get; set; }
    }
}
