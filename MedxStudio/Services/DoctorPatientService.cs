using MedxStudio.Data;
using MedxStudio.Models.DTO;
using MedxStudio.Models;
using Microsoft.EntityFrameworkCore;
using MedxStudio.Services.Interfaces;
using MedxStudio.Extension;

namespace MedxStudio.Services
{
    public class DoctorPatientService: IDoctorPatientService
    {
        private readonly HospitalContext _context;

        public DoctorPatientService(HospitalContext context)
        {
            _context = context;
        }

        public async Task<PatientFolderDto> GetPatientFolderAsync(int patientId, int? admissionId = null)
        {
            var patient = await _context.Patients
                .Include(p => p.Allergies).ThenInclude(pa => pa.Allergy)
                .Include(p => p.Conditions).ThenInclude(pc => pc.Condition)
                .FirstOrDefaultAsync(p => p.PatientID == patientId);

            if (patient == null)
                return null;

            PatientAdmission currentAdmission = null;
            if (admissionId.HasValue)
            {
                currentAdmission = await _context.PatientAdmissions
                    .Include(pa => pa.Bed)
                    .Include(pa => pa.Ward)
                    .Include(pa => pa.AdmittingDoctor).ThenInclude(d => d.User)
                    .FirstOrDefaultAsync(pa => pa.AdmissionID == admissionId);
            }

            var recentVitals = await _context.PatientVitals
                .Where(pv => pv.PatientID == patientId &&
                           (admissionId == null || pv.AdmissionID == admissionId) &&
                           pv.RecordedDate >= DateTime.Now.AddDays(-7))
                .OrderByDescending(pv => pv.RecordedDate)
                .Take(10)
                .ToListAsync();

            var recentTreatments = await _context.PatientTreatments
                .Include(pt => pt.PerformedBy).ThenInclude(pb => pb.User)
                .Where(pt => pt.PatientID == patientId &&
                           (admissionId == null || pt.AdmissionID == admissionId))
                .OrderByDescending(pt => pt.TreatmentDate)
                .Take(10)
                .ToListAsync();

            var activePrescriptions = await _context.PatientPrescriptions
                .Include(pp => pp.Medication)
                .Include(pp => pp.PrescribedBy).ThenInclude(pb => pb.User)
                .Where(pp => pp.PatientID == patientId && pp.Status == "Active" &&
                           (admissionId == null || pp.AdmissionID == admissionId))
                .ToListAsync();

            var pendingInstructions = await _context.DoctorInstructions
                .Include(di => di.Doctor).ThenInclude(d => d.User)
                .Where(di => di.PatientID == patientId && di.Status == "Active" &&
                           (admissionId == null || di.AdmissionID == admissionId))
                .OrderByDescending(di => di.InstructionDate)
                .ToListAsync();

            return new PatientFolderDto
            {
                Patient = patient,
                CurrentAdmission = currentAdmission,
                Allergies = patient.Allergies?.ToList() ?? new List<PatientAllergy>(),
                Conditions = patient.Conditions?.ToList() ?? new List<PatientCondition>(),
                RecentVitals = recentVitals,
                RecentTreatments = recentTreatments,
                ActivePrescriptions = activePrescriptions,
                PendingInstructions = pendingInstructions
            };
        }

        public async Task<List<Patient>> GetDoctorPatientsAsync(int doctorId, int? wardId = null)
        {
            var allowedStatuses = new[] { "Active", "Ready for Discharge" };

            var query = _context.PatientAdmissions
                .Include(pa => pa.Patient)
                .Include(pa => pa.Bed)
                .Include(pa => pa.Ward)
                .Where(pa => pa.AdmittingDoctorID == doctorId &&
                           allowedStatuses.Contains(pa.Status));

            if (wardId.HasValue)
                query = query.Where(pa => pa.WardID == wardId);

            var admissions = await query.OrderBy(pa => pa.Ward.WardName)
                                      .ThenBy(pa => pa.Bed.BedNumber)
                                      .ToListAsync();

            return admissions.Select(a => a.Patient).ToList();

            //var query = _context.PatientAdmissions
            //    .Include(pa => pa.Patient)
            //    .Include(pa => pa.Bed)
            //    .Include(pa => pa.Ward)
            //    .Where(pa => pa.AdmittingDoctorID == doctorId &&
            //               pa.Status.In("Active", "Ready for Discharge"));

            //if (wardId.HasValue)
            //    query = query.Where(pa => pa.WardID == wardId);

            //var admissions = await query.OrderBy(pa => pa.Ward.WardName)
            //                          .ThenBy(pa => pa.Bed.BedNumber)
            //                          .ToListAsync();

            //return admissions.Select(a => a.Patient).ToList();
        }

        public async Task<int> WriteDoctorInstructionsAsync(DoctorInstruction instruction)
        {
            // Validate that admission exists and is active
            var admission = await _context.PatientAdmissions
                .FirstOrDefaultAsync(a => a.AdmissionID == instruction.AdmissionID &&
                                          a.Status == "Active");

            if (admission == null)
            {
                throw new InvalidOperationException($"Cannot create doctor instruction: Active admission with ID {instruction.AdmissionID} does not exist.");
            }

            _context.DoctorInstructions.Add(instruction);
            await _context.SaveChangesAsync();
            return instruction.InstructionID;
        }

        public async Task<int> PrescribeMedicationAsync(PatientPrescription prescription)
        {
            // Calculate end date if duration is specified
            if (!string.IsNullOrEmpty(prescription.Duration))
            {
                if (prescription.Duration.Contains("day"))
                {
                    var days = ExtractNumberFromDuration(prescription.Duration);
                    prescription.EndDate = prescription.StartDate.AddDays(days);
                }
            }

            _context.PatientPrescriptions.Add(prescription);
            await _context.SaveChangesAsync();
            return prescription.PrescriptionID;
        }

        public async Task<int> CreateDoctorVisitScheduleAsync(DoctorVisitSchedule schedule)
        {
            _context.DoctorVisitSchedule.Add(schedule);
            await _context.SaveChangesAsync();
            return schedule.VisitScheduleID;
        }

        public async Task<int> RecordDoctorVisitAsync(DoctorVisit visit)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.DoctorVisits.Add(visit);
                await _context.SaveChangesAsync();

                // Update scheduled visit if applicable
                if (visit.VisitScheduleID.HasValue)
                {
                    var schedule = await _context.DoctorVisitSchedule.FindAsync(visit.VisitScheduleID);
                    if (schedule != null)
                    {
                        schedule.Status = "Completed";
                        schedule.ActualStartTime = DateTime.Now;
                        schedule.ActualEndTime = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return visit.VisitID;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<DoctorVisitSchedule>> GetDoctorScheduleAsync(int doctorId, DateTime? date = null)
        {
            var targetDate = date ?? DateTime.Today;

            return await _context.DoctorVisitSchedule
                .Include(dvs => dvs.Patient)
                .Include(dvs => dvs.Admission).ThenInclude(a => a.Bed)
                .Include(dvs => dvs.Admission).ThenInclude(a => a.Ward)
                .Where(dvs => dvs.DoctorID == doctorId &&
                            dvs.ScheduledDate.Date == targetDate.Date &&
                            dvs.Status == "Scheduled")
                .OrderBy(dvs => dvs.ScheduledDate)
                .ToListAsync();
        }

        public async Task InstructPatientDischargeAsync(int admissionId, int doctorId, string instructions)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var admission = await _context.PatientAdmissions.FindAsync(admissionId);
                if (admission == null)
                    throw new ArgumentException("Admission not found");

                // Create discharge instruction
                var instruction = new DoctorInstruction
                {
                    PatientID = admission.PatientID,
                    AdmissionID = admissionId,
                    DoctorID = doctorId,
                    InstructionType = "Discharge",
                    Instructions = instructions,
                    Priority = "High"
                };

                _context.DoctorInstructions.Add(instruction);

                // Update admission status
                admission.Status = "Ready for Discharge";
                admission.DischargeInstructions = instructions;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task RespondToNurseCommunicationAsync(int communicationId, string response)
        {
            var communication = await _context.NurseDoctorCommunication.FindAsync(communicationId);
            if (communication != null)
            {
                communication.Status = "Responded";
                communication.ResponseMessage = response;
                communication.ResponseDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<NurseDoctorCommunication>> GetPendingCommunicationsAsync(int doctorId)
        {
           return await _context.NurseDoctorCommunication
                .Include(ndc => ndc.Nurse).ThenInclude(n => n.User)
                .Include(ndc => ndc.Patient)
                .Where(ndc => ndc.DoctorID == doctorId && ndc.Status == "Sent")
                .OrderByDescending(ndc => ndc.Priority == "Urgent")
                .ThenByDescending(ndc => ndc.Priority == "High")
                .ThenBy(ndc => ndc.CommunicationDate)
                .ToListAsync();
        }

        private int ExtractNumberFromDuration(string duration)
        {
            var numbers = System.Text.RegularExpressions.Regex.Match(duration, @"\d+");
            return numbers.Success ? int.Parse(numbers.Value) : 1;
        }
    }
}
