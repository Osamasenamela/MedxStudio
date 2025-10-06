using MedxStudio.Models;
using MedxStudio.Models.DTO;

namespace MedxStudio.Services.Interfaces
{
    public interface IPatientManagementService
    {
        // Patient Management
        Task<int> AdmitPatientAsync(PatientAdmissionRequest request);
        Task DischargePatientAsync(int admissionId, string instructions, int dischargedById);
        Task<List<PatientSearchResult>> SearchPatientsAsync(string searchTerm);

        // Patient Information
        Task AddPatientAllergyAsync(PatientAllergy allergy);
        Task AddPatientConditionAsync(PatientCondition condition);
        Task<Patient> GetPatientByIdAsync(int patientId);
        Task<PatientAdmission> GetAdmissionByIdAsync(int admissionId);

        // Ward Management
        Task<List<PatientMovement>> GetPatientMovementsAsync(int patientId);
        Task<List<WardOccupancyDto>> GetWardOccupancyAsync(int? wardId = null);

        Task<PatientAdmission> GetActiveAdmissionAsync(int patientId);
        Task<int> GetTotalPatientsCountAsync();
    }
}
