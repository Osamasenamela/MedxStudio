using MedxStudio.Models;
using MedxStudio.Services.Interfaces;
using MedxStudio.ViewModels.PatientCare;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MedxStudio.Controllers
{
    
        [Authorize(Policy = "MedicalStaff")]
        public class PatientCareController : Controller
        {
            private readonly IPatientCareService _careService;
            private readonly IPatientManagementService _patientService;

            public PatientCareController(IPatientCareService careService,
                                       IPatientManagementService patientService)
            {
                _careService = careService;
                _patientService = patientService;
            }

            // Dashboard
            public async Task<IActionResult> Index()
            {
                var userRole = User.FindFirst(ClaimTypes.Role).Value;

                if (userRole == "Nursing Sister")
                {
                    var scheduledMeds = await _careService.GetScheduledMedicationsDueAsync();
                    return View("NursingSisterDashboard", scheduledMeds);
                }

                return View("NurseDashboard");
            }

            // Record Patient Vitals
            [HttpGet]
            [Authorize(Roles = "Nurse")]
            public async Task<IActionResult> RecordVitals(int patientId, int admissionId)
            {
                var patient = await _patientService.GetPatientByIdAsync(patientId);
                if (patient == null)
                {
                    return NotFound();
                }

                var viewModel = new RecordVitalsViewModel
                {
                    PatientID = patientId,
                    AdmissionID = admissionId,
                    PatientName = patient.FullName
                };

                return View(viewModel);
            }

            [HttpPost]
            [Authorize(Roles = "Nurse")]
            public async Task<IActionResult> RecordVitals(RecordVitalsViewModel model)
            {
                if (ModelState.IsValid)
                {
                    var employeeId = int.Parse(User.FindFirst("EmployeeID").Value);

                    var vitals = new PatientVital
                    {
                        PatientID = model.PatientID,
                        AdmissionID = model.AdmissionID,
                        RecordedByID = employeeId,
                        BloodPressureSystolic = model.BloodPressureSystolic,
                        BloodPressureDiastolic = model.BloodPressureDiastolic,
                        Temperature = model.Temperature,
                        HeartRate = model.HeartRate,
                        RespiratoryRate = model.RespiratoryRate,
                        OxygenSaturation = model.OxygenSaturation,
                        BloodSugar = model.BloodSugar,
                        Weight = model.Weight,
                        Height = model.Height,
                        Notes = model.Notes
                    };

                    await _careService.RecordPatientVitalsAsync(vitals);
                    TempData["Success"] = "Vitals recorded successfully!";
                    return RedirectToAction("ViewVitals", new { patientId = model.PatientID, admissionId = model.AdmissionID });
                }

                var patient = await _patientService.GetPatientByIdAsync(model.PatientID);
                model.PatientName = patient.FullName;
                return View(model);
            }

            // View Patient Vitals
            [HttpGet]
            public async Task<IActionResult> ViewVitals(int patientId, int? admissionId = null)
            {
                var patient = await _patientService.GetPatientByIdAsync(patientId);
                var vitals = await _careService.GetPatientVitalsAsync(patientId, admissionId);

                var viewModel = new ViewVitalsViewModel
                {
                    Patient = patient,
                    Vitals = vitals
                };

                return View(viewModel);
            }

            // Record Treatment
            [HttpGet]
            [Authorize(Roles = "Nurse")]
            public async Task<IActionResult> RecordTreatment(int patientId, int admissionId)
            {
                var patient = await _patientService.GetPatientByIdAsync(patientId);
                if (patient == null)
                {
                    return NotFound();
                }

                var viewModel = new RecordTreatmentViewModel
                {
                    PatientID = patientId,
                    AdmissionID = admissionId,
                    PatientName = patient.FullName
                };

                return View(viewModel);
            }

            [HttpPost]
            [Authorize(Roles = "Nurse")]
            public async Task<IActionResult> RecordTreatment(RecordTreatmentViewModel model)
            {
                if (ModelState.IsValid)
                {
                    var employeeId = int.Parse(User.FindFirst("EmployeeID").Value);

                    var treatment = new PatientTreatment
                    {
                        PatientID = model.PatientID,
                        AdmissionID = model.AdmissionID,
                        TreatmentType = model.TreatmentType,
                        TreatmentDescription = model.TreatmentDescription,
                        PerformedByID = employeeId,
                        Notes = model.Notes
                    };

                    await _careService.RecordPatientTreatmentAsync(treatment);
                    TempData["Success"] = "Treatment recorded successfully!";
                    return RedirectToAction("ViewTreatments", new { patientId = model.PatientID });
                }

                var patient = await _patientService.GetPatientByIdAsync(model.PatientID);
                model.PatientName = patient.FullName;
                return View(model);
            }

            // Contact Doctor
            [HttpGet]
            [Authorize(Roles = "Nurse")]
            public async Task<IActionResult> ContactDoctor(int patientId, int admissionId)
            {
                var patient = await _patientService.GetPatientByIdAsync(patientId);
                var viewModel = new ContactDoctorViewModel
                {
                    PatientID = patientId,
                    AdmissionID = admissionId,
                    PatientName = patient.FullName,
                    Subject = "",
                    Message = ""
                };

                return View(viewModel);
            }

            [HttpPost]
            [Authorize(Roles = "Nurse")]
            public async Task<IActionResult> ContactDoctor(ContactDoctorViewModel model)
            {
                if (ModelState.IsValid)
                {
                    var nurseId = int.Parse(User.FindFirst("EmployeeID").Value);

                    var communication = new NurseDoctorCommunication
                    {
                        PatientID = model.PatientID,
                        AdmissionID = model.AdmissionID,
                        NurseID = nurseId,
                        DoctorID = model.DoctorID,
                        Subject = model.Subject,
                        Message = model.Message,
                        Priority = model.Priority
                    };

                    await _careService.ContactDoctorAsync(communication);
                    TempData["Success"] = "Message sent to doctor successfully!";
                    return RedirectToAction(nameof(Index));
                }

                return View(model);
            }

            // Administer Scheduled Medication (Nursing Sister)
            [HttpGet]
            [Authorize(Roles = "Nursing Sister")]
            public async Task<IActionResult> ScheduledMedications()
            {
                var medications = await _careService.GetScheduledMedicationsDueAsync();
                return View(medications);
            }

            [HttpPost]
            [Authorize(Roles = "Nursing Sister")]
            public async Task<IActionResult> AdministerMedication(int prescriptionId, string dosage, string status, string notes)
            {
                var nursingSisterId = int.Parse(User.FindFirst("EmployeeID").Value);
                await _careService.AdministerScheduledMedicationAsync(prescriptionId, nursingSisterId, dosage, status, notes);

                TempData["Success"] = "Medication administered successfully!";
                return RedirectToAction(nameof(ScheduledMedications));
            }

            // View Doctor Instructions
            [HttpGet]
            public async Task<IActionResult> ViewInstructions(int patientId, int? admissionId = null)
            {
                var instructions = await _careService.GetDoctorInstructionsAsync(patientId, admissionId);
                var patient = await _patientService.GetPatientByIdAsync(patientId);

                var viewModel = new ViewInstructionsViewModel
                {
                    Patient = patient,
                    Instructions = instructions
                };

                return View(viewModel);
            }

            [HttpPost]
            public async Task<IActionResult> CompleteInstruction(int instructionId)
            {
                var employeeId = int.Parse(User.FindFirst("EmployeeID").Value);
                await _careService.CompleteInstructionAsync(instructionId, employeeId);

                TempData["Success"] = "Instruction marked as completed!";
                return RedirectToAction(nameof(Index));
            }
        }

    
}
