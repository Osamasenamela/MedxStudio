using MedxStudio.Models;
using MedxStudio.Models.DTO;
using MedxStudio.Services.Interfaces;
using MedxStudio.ViewModels.PatientManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MedxStudio.Controllers
{
    [Authorize(Policy = "WardAdmin")]
    public class PatientManagementController : Controller
    {
        private readonly IPatientManagementService _patientService;
        private readonly IAdministrationService _adminService;

        public PatientManagementController(IPatientManagementService patientService,IAdministrationService adminService)
        {
            _patientService = patientService;
            _adminService = adminService;
        }

        // Dashboard
        public async Task<IActionResult> Index()
        {
            var occupancyData = await _patientService.GetWardOccupancyAsync();
            return View(occupancyData);
        }

        // Patient Search
        [HttpGet]
        public IActionResult Search()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                ModelState.AddModelError("", "Please enter a search term.");
                return View();
            }

            var patients = await _patientService.SearchPatientsAsync(searchTerm);
            return View("SearchResults", patients);
        }

        // Admit Patient
        [HttpGet]
        public async Task<IActionResult> AdmitPatient()
        {
            var viewModel = new AdmitPatientViewModel();
            await PopulateAdmissionDropdowns(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> AdmitPatient(AdmitPatientViewModel model)
        {
            if (ModelState.IsValid)
            {
                var request = new PatientAdmissionRequest
                {
                    PatientNumber = model.PatientNumber,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    DateOfBirth = model.DateOfBirth,
                    Gender = model.Gender,
                    PhoneNumber = model.PhoneNumber,
                    Address = model.Address,
                    EmergencyContactName = model.EmergencyContactName,
                    EmergencyContactPhone = model.EmergencyContactPhone,
                    BloodType = model.BloodType,
                    BedID = model.BedID,
                    AdmittingDoctorID = model.AdmittingDoctorID,
                    AdmissionReason = model.AdmissionReason,
                    AdmissionType = model.AdmissionType,
                    WardAdminID = int.Parse(User.FindFirst("EmployeeID").Value)
                };

                var admissionId = await _patientService.AdmitPatientAsync(request);
                TempData["Success"] = "Patient admitted successfully!";
                return RedirectToAction("PatientDetails", new { id = admissionId });
            }

            await PopulateAdmissionDropdowns(model);
            return View(model);
        }

        // Discharge Patient
        [HttpGet]
        public async Task<IActionResult> DischargePatient(int admissionId)
        {
            var admission = await _patientService.GetAdmissionByIdAsync(admissionId);
            if (admission == null)
            {
                return NotFound();
            }

            var viewModel = new DischargePatientViewModel
            {
                AdmissionID = admissionId,
                PatientName = admission.Patient.FullName,
                AdmissionDate = admission.AdmissionDate,
                BedNumber = admission.Bed.BedNumber,
                WardName = admission.Ward.WardName
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> DischargePatient(DischargePatientViewModel model)
        {
            if (ModelState.IsValid)
            {
                var wardAdminId = int.Parse(User.FindFirst("EmployeeID").Value);
                await _patientService.DischargePatientAsync(model.AdmissionID,
                    model.DischargeInstructions, wardAdminId);

                TempData["Success"] = "Patient discharged successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // Patient Details
        public async Task<IActionResult> PatientDetails(int id)
        {
            var admission = await _patientService.GetAdmissionByIdAsync(id);
            if (admission == null)
            {
                return NotFound();
            }

            return View(admission);
        }

        // Add Patient Allergy
        [HttpGet]
        public async Task<IActionResult> AddAllergy(int patientId)
        {
            var patient = await _patientService.GetPatientByIdAsync(patientId);
            if (patient == null)
            {
                return NotFound();
            }

            var viewModel = new AddAllergyViewModel
            {
                PatientID = patientId,
                PatientName = patient.FullName
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddAllergy(AddAllergyViewModel model)
        {
            if (ModelState.IsValid)
            {
                var allergy = new PatientAllergy
                {
                    PatientID = model.PatientID,
                    AllergyID = model.AllergyID,
                    Severity = model.Severity,
                    Notes = model.Notes,
                    DiagnosedDate = model.DiagnosedDate
                };

                await _patientService.AddPatientAllergyAsync(allergy);
                TempData["Success"] = "Allergy added successfully!";
                return RedirectToAction("PatientDetails", new { id = model.PatientID });
            }

            return View(model);
        }

        private async Task PopulateAdmissionDropdowns(AdmitPatientViewModel model)
        {
            var beds = await _adminService.GetAvailableBedsAsync();
            var employees = await _adminService.GetEmployeesAsync();
            var doctors = employees.Where(e => e.User.Role.RoleName == "Doctor").ToList();

            model.AvailableBeds = beds.Select(b => new SelectListItem
            {
                Value = b.BedID.ToString(),
                Text = $"{b.Ward.WardName} - {b.BedNumber}"
            }).ToList();

            model.AvailableDoctors = doctors.Select(d => new SelectListItem
            {
                Value = d.EmployeeID.ToString(),
                Text = d.User.FullName
            }).ToList();
        }
    }
}
