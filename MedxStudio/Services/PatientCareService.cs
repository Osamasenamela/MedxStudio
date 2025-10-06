using MedxStudio.Data;
using MedxStudio.Models;
using MedxStudio.Models.DTO;
using MedxStudio.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MedxStudio.Services
{
    public class PatientCareService :IPatientCareService

    {
        private readonly HospitalContext _context;

        public PatientCareService(HospitalContext context)
        {
            _context = context;
        }

        // Vitals Management
        public async Task<int> RecordPatientVitalsAsync(PatientVital vitals)
        {
            _context.PatientVitals.Add(vitals);
            await _context.SaveChangesAsync();
            return vitals.VitalID;
        }

        public async Task<List<PatientVital>> GetPatientVitalsAsync(int patientId, int? admissionId = null, int days = 7)
        {
            var query = _context.PatientVitals
                .Include(pv => pv.RecordedBy).ThenInclude(rb => rb.User)
                .Where(pv => pv.PatientID == patientId &&
                           pv.RecordedDate >= DateTime.Now.AddDays(-days));

            if (admissionId.HasValue)
                query = query.Where(pv => pv.AdmissionID == admissionId);

            return await query.OrderByDescending(pv => pv.RecordedDate).ToListAsync();
        }

        // Treatment Management
        public async Task<int> RecordPatientTreatmentAsync(PatientTreatment treatment)
        {
            _context.PatientTreatments.Add(treatment);
            await _context.SaveChangesAsync();
            return treatment.TreatmentID;
        }

        public async Task<List<PatientTreatment>> GetPatientTreatmentsAsync(int patientId, int? admissionId = null)
        {
            var query = _context.PatientTreatments
                .Include(pt => pt.PerformedBy).ThenInclude(pb => pb.User)
                .Where(pt => pt.PatientID == patientId);

            if (admissionId.HasValue)
                query = query.Where(pt => pt.AdmissionID == admissionId);

            return await query.OrderByDescending(pt => pt.TreatmentDate).ToListAsync();
        }

        // Medication Management
        public async Task<int> AdministerNonScheduledMedicationAsync(MedicationAdministrationRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Create prescription for non-scheduled medication
                var prescription = new PatientPrescription
                {
                    PatientID = request.PatientID,
                    AdmissionID = request.AdmissionID,
                    MedicationID = request.MedicationID,
                    PrescribedByID = request.PrescribedByID,
                    Dosage = request.DosageGiven,
                    Frequency = "As Needed",
                    IsScheduled = false,
                    Instructions = request.Notes,
                    Status = "Completed"
                };

                _context.PatientPrescriptions.Add(prescription);
                await _context.SaveChangesAsync();

                // Record administration
                var administration = new MedicationAdministration
                {
                    PrescriptionID = prescription.PrescriptionID,
                    PatientID = request.PatientID,
                    AdministeredByID = request.AdministeredByID,
                    DosageGiven = request.DosageGiven,
                    Status = "Given",
                    Notes = request.Notes
                };

                _context.MedicationAdministrations.Add(administration);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return administration.AdministrationID;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<int> AdministerScheduledMedicationAsync(int prescriptionId, int administeredById,
            string dosage, string status, string notes)
        {
            var prescription = await _context.PatientPrescriptions.FindAsync(prescriptionId);
            if (prescription == null)
                throw new ArgumentException("Prescription not found");

            var administration = new MedicationAdministration
            {
                PrescriptionID = prescriptionId,
                PatientID = prescription.PatientID,
                AdministeredByID = administeredById,
                DosageGiven = dosage,
                Status = status,
                Notes = notes
            };

            _context.MedicationAdministrations.Add(administration);
            await _context.SaveChangesAsync();
            return administration.AdministrationID;
        }

        public async Task<List<PatientPrescription>> GetScheduledMedicationsDueAsync(int? wardId = null)
        {
            var query = _context.PatientPrescriptions
                .Include(pp => pp.Patient)
                .Include(pp => pp.Admission).ThenInclude(a => a.Bed)
                .Include(pp => pp.Admission).ThenInclude(a => a.Ward)
                .Include(pp => pp.Medication)
                .Where(pp => pp.IsScheduled && pp.Status == "Active" &&
                           pp.StartDate <= DateTime.Now &&
                           (pp.EndDate == null || pp.EndDate >= DateTime.Now) &&
                           pp.Admission.Status == "Active");

            if (wardId.HasValue)
                query = query.Where(pp => pp.Admission.WardID == wardId);

            return await query.OrderBy(pp => pp.Patient.LastName).ToListAsync();
        }

        // Communication
        public async Task<int> ContactDoctorAsync(NurseDoctorCommunication communication)
        {
            _context.NurseDoctorCommunication.Add(communication);
            await _context.SaveChangesAsync();
            return communication.CommunicationID;
        }

        public async Task<List<DoctorInstruction>> GetDoctorInstructionsAsync(int patientId, int? admissionId = null, string status = "Active")
        {
            var query = _context.DoctorInstructions
                .Include(di => di.Doctor).ThenInclude(d => d.User)
                .Include(di => di.CompletedBy).ThenInclude(cb => cb.User)
                .Where(di => di.PatientID == patientId);

            if (admissionId.HasValue)
                query = query.Where(di => di.AdmissionID == admissionId);

            if (status != "All")
                query = query.Where(di => di.Status == status);

            return await query.OrderByDescending(di => di.InstructionDate)
                             .ThenByDescending(di => di.Priority)
                             .ToListAsync();
        }

        public async Task CompleteInstructionAsync(int instructionId, int completedById)
        {
            var instruction = await _context.DoctorInstructions.FindAsync(instructionId);
            if (instruction != null)
            {
                instruction.Status = "Completed";
                instruction.CompletedByID = completedById;
                instruction.CompletedDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }
    }
}
