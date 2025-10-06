using MedxStudio.Models;
using MedxStudio.Models.DTO;

namespace MedxStudio.Services.Interfaces
{
    public interface IPatientCareService
    {
        // Vitals Management
        Task<int> RecordPatientVitalsAsync(PatientVital vitals);
        Task<List<PatientVital>> GetPatientVitalsAsync(int patientId, int? admissionId = null, int days = 7);

        // Treatment Management
        Task<int> RecordPatientTreatmentAsync(PatientTreatment treatment);
        Task<List<PatientTreatment>> GetPatientTreatmentsAsync(int patientId, int? admissionId = null);

        // Medication Management
        Task<int> AdministerNonScheduledMedicationAsync(MedicationAdministrationRequest request);
        Task<int> AdministerScheduledMedicationAsync(int prescriptionId, int administeredById, string dosage, string status, string notes);
        Task<List<PatientPrescription>> GetScheduledMedicationsDueAsync(int? wardId = null);

        // Communication
        Task<int> ContactDoctorAsync(NurseDoctorCommunication communication);
        Task<List<DoctorInstruction>> GetDoctorInstructionsAsync(int patientId, int? admissionId = null, string status = "Active");
        Task CompleteInstructionAsync(int instructionId, int completedById);
       
    }
}
