using MedxStudio.Models;
using MedxStudio.Models.DTO;

namespace MedxStudio.Services.Interfaces
{
    public interface IDoctorPatientService
    {
        // Patient Information
        Task<PatientFolderDto> GetPatientFolderAsync(int patientId, int? admissionId = null);
        Task<List<Patient>> GetDoctorPatientsAsync(int doctorId, int? wardId = null);

        // Instructions and Prescriptions
        Task<int> WriteDoctorInstructionsAsync(DoctorInstruction instruction);
        Task<int> PrescribeMedicationAsync(PatientPrescription prescription);

        // Visit Management
        Task<int> CreateDoctorVisitScheduleAsync(DoctorVisitSchedule schedule);
        Task<int> RecordDoctorVisitAsync(DoctorVisit visit);
        Task<List<DoctorVisitSchedule>> GetDoctorScheduleAsync(int doctorId, DateTime? date = null);

        // Discharge Management
        Task InstructPatientDischargeAsync(int admissionId, int doctorId, string instructions);

        // Communication
        Task RespondToNurseCommunicationAsync(int communicationId, string response);
        Task<List<NurseDoctorCommunication>> GetPendingCommunicationsAsync(int doctorId);
    }
}

