using MedxStudio.Data;
using MedxStudio.Models.DTO;
using MedxStudio.Models;
using MedxStudio.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace MedxStudio.Services
{
    public class PatientManagementService : IPatientManagementService
    {
        private readonly HospitalContext _context;

        public PatientManagementService(HospitalContext context)
        {
            _context = context;
        }

        public async Task<int> AdmitPatientAsync(PatientAdmissionRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Check if patient exists
                var existingPatient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.PatientNumber == request.PatientNumber);

                Patient patient;
                if (existingPatient == null)
                {
                    // Create new patient
                    patient = new Patient
                    {
                        PatientNumber = request.PatientNumber,
                        FirstName = request.FirstName,
                        LastName = request.LastName,
                        DateOfBirth = request.DateOfBirth,
                        Gender = request.Gender,
                        PhoneNumber = request.PhoneNumber,
                        Address = request.Address,
                        EmergencyContactName = request.EmergencyContactName,
                        EmergencyContactPhone = request.EmergencyContactPhone,
                        BloodType = request.BloodType
                    };

                    _context.Patients.Add(patient);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    patient = existingPatient;
                }

                // Check bed availability
                var bed = await _context.Beds.FindAsync(request.BedID);
                if (bed == null || bed.IsOccupied)
                    throw new InvalidOperationException("Bed is not available");

                // Create admission
                var admission = new PatientAdmission
                {
                    PatientID = patient.PatientID,
                    BedID = request.BedID,
                    WardID = bed.WardID,
                    AdmittingDoctorID = request.AdmittingDoctorID,
                    AdmissionReason = request.AdmissionReason,
                    AdmissionType = request.AdmissionType,
                    WardAdminID = request.WardAdminID
                };

                _context.PatientAdmissions.Add(admission);
                await _context.SaveChangesAsync();

                // Mark bed as occupied
                bed.IsOccupied = true;
                await _context.SaveChangesAsync();

                // Log movement
                var movement = new PatientMovement
                {
                    PatientID = patient.PatientID,
                    AdmissionID = admission.AdmissionID,
                    ToBedID = request.BedID,
                    ToWardID = bed.WardID,
                    MovementType = "Check-in",
                    AuthorizedByID = request.WardAdminID
                };

                _context.PatientMovements.Add(movement);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return admission.AdmissionID;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task DischargePatientAsync(int admissionId, string instructions, int dischargedById)
        {
            var admission = await _context.PatientAdmissions
                .Include(pa => pa.Bed)
                .FirstOrDefaultAsync(pa => pa.AdmissionID == admissionId);

            if (admission == null)
                throw new ArgumentException("Admission not found");

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Update admission
                admission.DischargeDate = DateTime.Now;
                admission.Status = "Discharged";
                admission.DischargeInstructions = instructions;

                // Free bed
                admission.Bed.IsOccupied = false;

                // Log movement
                var movement = new PatientMovement
                {
                    PatientID = admission.PatientID,
                    AdmissionID = admissionId,
                    FromBedID = admission.BedID,
                    FromWardID = admission.WardID,
                    MovementType = "Check-out",
                    AuthorizedByID = dischargedById
                };

                _context.PatientMovements.Add(movement);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<PatientSearchResult>> SearchPatientsAsync(string searchTerm)
        {
            var patients = await _context.Patients
                .Include(p => p.Admissions.Where(a => a.Status == "Active"))
                .ThenInclude(a => a.Bed)
                .Include(p => p.Admissions.Where(a => a.Status == "Active"))
                .ThenInclude(a => a.Ward)
                .Where(p => p.PatientNumber.Contains(searchTerm) ||
                           p.FirstName.Contains(searchTerm) ||
                           p.LastName.Contains(searchTerm) ||
                           p.PhoneNumber.Contains(searchTerm))
                .ToListAsync();

            return patients.Select(p => new PatientSearchResult
            {
                PatientID = p.PatientID,
                PatientNumber = p.PatientNumber,
                PatientName = p.FullName,
                DateOfBirth = p.DateOfBirth,
                PhoneNumber = p.PhoneNumber,
                Status = p.Admissions.Any(a => a.Status == "Active") ? "Currently Admitted" : "Not Admitted",
                BedNumber = p.Admissions.FirstOrDefault(a => a.Status == "Active")?.Bed?.BedNumber,
                WardName = p.Admissions.FirstOrDefault(a => a.Status == "Active")?.Ward?.WardName
            }).ToList();
        }

        public async Task AddPatientAllergyAsync(PatientAllergy allergy)
        {
            _context.PatientAllergies.Add(allergy);
            await _context.SaveChangesAsync();
        }

        public async Task AddPatientConditionAsync(PatientCondition condition)
        {
            _context.PatientConditions.Add(condition);
            await _context.SaveChangesAsync();
        }

        public async Task<Patient> GetPatientByIdAsync(int patientId)
        {
            return await _context.Patients
                .Include(p => p.Allergies).ThenInclude(pa => pa.Allergy)
                .Include(p => p.Conditions).ThenInclude(pc => pc.Condition)
                .FirstOrDefaultAsync(p => p.PatientID == patientId);
        }

        public async Task<PatientAdmission> GetAdmissionByIdAsync(int admissionId)
        {
            return await _context.PatientAdmissions
                .Include(pa => pa.Patient)
                .Include(pa => pa.Bed)
                .Include(pa => pa.Ward)
                .Include(pa => pa.AdmittingDoctor).ThenInclude(d => d.User)
                .FirstOrDefaultAsync(pa => pa.AdmissionID == admissionId);
        }

        public async Task<List<PatientMovement>> GetPatientMovementsAsync(int patientId)
        {
            return await _context.PatientMovements
                .Include(pm => pm.FromWard)
                .Include(pm => pm.ToWard)
                .Include(pm => pm.FromBed)
                .Include(pm => pm.ToBed)
                .Include(pm => pm.AuthorizedBy).ThenInclude(e => e.User)
                .Where(pm => pm.PatientID == patientId)
                .OrderByDescending(pm => pm.MovementDate)
                .ToListAsync();
        }

        public async Task<List<WardOccupancyDto>> GetWardOccupancyAsync(int? wardId = null)
        {
            var query = _context.Wards.Where(w => w.IsActive);
            if (wardId.HasValue)
                query = query.Where(w => w.WardID == wardId);

            var wards = await query.ToListAsync();
            var result = new List<WardOccupancyDto>();

            foreach (var ward in wards)
            {
                var currentOccupancy = await _context.PatientAdmissions
                    .CountAsync(pa => pa.WardID == ward.WardID && pa.Status == "Active");

                result.Add(new WardOccupancyDto
                {
                    WardID = ward.WardID,
                    WardName = ward.WardName,
                    Capacity = ward.Capacity,
                    CurrentOccupancy = currentOccupancy,
                    AvailableBeds = ward.Capacity - currentOccupancy,
                    OccupancyRate = ward.Capacity > 0 ? (decimal)currentOccupancy / ward.Capacity * 100 : 0
                });
            }

            return result.OrderBy(r => r.WardName).ToList();
        }
        public async Task<PatientAdmission> GetActiveAdmissionAsync(int patientId)
        {
            return await _context.PatientAdmissions
                .Include(pa => pa.Patient)
                .Include(pa => pa.Bed)
                .Include(pa => pa.Ward)
                .FirstOrDefaultAsync(pa => pa.PatientID == patientId && pa.Status == "Active");
        }

        public async Task<int> GetTotalPatientsCountAsync()
        {
            return await _context.Patients.CountAsync();
        }

        //public async Task<IActionResult> GenerateConsumablesReport()
        //{
        //    // Your report generation logic here
        //    var consumables = await _adminService.GetConsumablesAsync();

        //    // Return a view with report data, or generate PDF/Excel file
        //    return View("ConsumablesReport", consumables);
        //}
    }   


}
