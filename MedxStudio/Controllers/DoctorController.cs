using MedxStudio.Models;
using MedxStudio.Services.Interfaces;
using MedxStudio.ViewModels.Doctor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedxStudio.Controllers
{
    
        [Authorize(Policy = "Doctor")]
        public class DoctorController : Controller
        {
            private readonly IDoctorPatientService _doctorService;
            private readonly IPatientManagementService _patientService;

            public DoctorController(IDoctorPatientService doctorService,
                                  IPatientManagementService patientService)
            {
                _doctorService = doctorService;
                _patientService = patientService;
            }

            // Doctor Dashboard
            public async Task<IActionResult> Index()
            {
                var doctorId = int.Parse(User.FindFirst("EmployeeID").Value);
                var patients = await _doctorService.GetDoctorPatientsAsync(doctorId);
                var pendingCommunications = await _doctorService.GetPendingCommunicationsAsync(doctorId);
                var schedule = await _doctorService.GetDoctorScheduleAsync(doctorId, DateTime.Today);

                var viewModel = new DoctorDashboardViewModel
                {
                    Patients = patients,
                    PendingCommunications = pendingCommunications,
                    TodaySchedule = schedule
                };

                return View(viewModel);
            }

            // View Patient Folder
        [HttpGet]
             public async Task<IActionResult> WriteInstructions(int patientId, int? admissionId = null)
             {
                var patient = await _patientService.GetPatientByIdAsync(patientId);
                if (patient == null)
                {
                     TempData["Error"] = "Patient not found.";
                    return RedirectToAction(nameof(Index));
                }

                    // If no admission ID provided, get it through service
                 if (!admissionId.HasValue)
                 {
                    var activeAdmission = await _patientService.GetActiveAdmissionAsync(patientId);
                    if (activeAdmission == null)
                    {
                     TempData["Error"] = "No active admission found for this patient.";
                        return RedirectToAction(nameof(Index));
                    }
                     admissionId = activeAdmission.AdmissionID;
                 }       

                var viewModel = new WriteInstructionsViewModel
                {
                    PatientID = patientId,
                     AdmissionID = admissionId.Value,
                    PatientName = patient.FullName
                };

                return View(viewModel);
             }


        [HttpPost]
            public async Task<IActionResult> WriteInstructions(WriteInstructionsViewModel model)
            {
                if (ModelState.IsValid)
                {
                    var doctorId = int.Parse(User.FindFirst("EmployeeID").Value);

                    var instruction = new DoctorInstruction
                    {
                        PatientID = model.PatientID,
                        AdmissionID = model.AdmissionID,
                        DoctorID = doctorId,
                        InstructionType = model.InstructionType,
                        Instructions = model.Instructions,
                        Priority = model.Priority
                    };

                    await _doctorService.WriteDoctorInstructionsAsync(instruction);
                    TempData["Success"] = "Instructions written successfully!";
                    return RedirectToAction("PatientFolder", new { patientId = model.PatientID, admissionId = model.AdmissionID });
                }

                return View(model);
            }

            // Prescribe Medication
            [HttpGet]
            public async Task<IActionResult> PrescribeMedication(int patientId, int admissionId)
            {
                var patient = await _patientService.GetPatientByIdAsync(patientId);
                var viewModel = new PrescribeMedicationViewModel
                {
                    PatientID = patientId,
                    AdmissionID = admissionId,
                    PatientName = patient.FullName
                };

                return View(viewModel);
            }

            [HttpPost]
            public async Task<IActionResult> PrescribeMedication(PrescribeMedicationViewModel model)
            {
                if (ModelState.IsValid)
                {
                    var doctorId = int.Parse(User.FindFirst("EmployeeID").Value);

                    var prescription = new PatientPrescription
                    {
                        PatientID = model.PatientID,
                        AdmissionID = model.AdmissionID > 0 ? model.AdmissionID : null,
                        MedicationID = model.MedicationID,
                        PrescribedByID = doctorId,
                        Dosage = model.Dosage,
                        Frequency = model.Frequency,
                        Duration = model.Duration,
                        IsScheduled = model.IsScheduled,
                        StartDate = model.StartDate,
                        Instructions = model.Instructions
                    };

                    await _doctorService.PrescribeMedicationAsync(prescription);
                    TempData["Success"] = "Medication prescribed successfully!";
                    
                    // Redirect based on whether there's an admission or not
                    if (model.AdmissionID > 0)
                    {
                        return RedirectToAction("PatientFolder", new { patientId = model.PatientID, admissionId = model.AdmissionID });
                    }
                    else
                    {
                        return RedirectToAction("Index", "Doctor");
                    }
                }

                return View(model);
            }

            // Schedule Visit
            [HttpGet]
            public async Task<IActionResult> ScheduleVisit(int patientId, int admissionId)
            {
                var patient = await _patientService.GetPatientByIdAsync(patientId);
                var viewModel = new ScheduleVisitViewModel
                {
                    PatientID = patientId,
                    AdmissionID = admissionId,
                    PatientName = patient.FullName,
                    ScheduledDate = DateTime.Now.AddHours(1)
                };

                return View(viewModel);
            }

            [HttpPost]
            public async Task<IActionResult> ScheduleVisit(ScheduleVisitViewModel model)
            {
                if (ModelState.IsValid)
                {
                    var doctorId = int.Parse(User.FindFirst("EmployeeID").Value);

                    var schedule = new DoctorVisitSchedule
                    {
                        PatientID = model.PatientID,
                        AdmissionID = model.AdmissionID,
                        DoctorID = doctorId,
                        ScheduledDate = model.ScheduledDate,
                        EstimatedDuration = model.EstimatedDuration,
                        VisitType = model.VisitType,
                        Notes = model.Notes,
                        CreatedByID = doctorId
                    };

                    await _doctorService.CreateDoctorVisitScheduleAsync(schedule);
                    TempData["Success"] = "Visit scheduled successfully!";
                    return RedirectToAction(nameof(Index));
                }

                return View(model);
            }

            // Record Visit
            [HttpGet]
            public async Task<IActionResult> RecordVisit(int patientId, int admissionId, int? scheduleId = null)
            {
                var patient = await _patientService.GetPatientByIdAsync(patientId);
                var viewModel = new RecordVisitViewModel
                {
                    PatientID = patientId,
                    AdmissionID = admissionId,
                    VisitScheduleID = scheduleId,
                    PatientName = patient.FullName
                };

                return View(viewModel);
            }

            [HttpPost]
            public async Task<IActionResult> RecordVisit(RecordVisitViewModel model)
            {
                if (ModelState.IsValid)
                {
                    var doctorId = int.Parse(User.FindFirst("EmployeeID").Value);

                    var visit = new DoctorVisit
                    {
                        VisitScheduleID = model.VisitScheduleID,
                        PatientID = model.PatientID,
                        AdmissionID = model.AdmissionID,
                        DoctorID = doctorId,
                        VisitNotes = model.VisitNotes,
                        Diagnosis = model.Diagnosis,
                        TreatmentPlan = model.TreatmentPlan,
                        FollowUpRequired = model.FollowUpRequired,
                        FollowUpDate = model.FollowUpDate
                    };

                    await _doctorService.RecordDoctorVisitAsync(visit);
                    TempData["Success"] = "Visit recorded successfully!";
                    return RedirectToAction("PatientFolder", new { patientId = model.PatientID, admissionId = model.AdmissionID });
                }

                return View(model);
            }

            // Instruct Discharge
            [HttpGet]
            public async Task<IActionResult> InstructDischarge(int admissionId)
            {
                var admission = await _patientService.GetAdmissionByIdAsync(admissionId);
                if (admission == null)
                {
                    return NotFound();
                }

                var viewModel = new InstructDischargeViewModel
                {
                    AdmissionID = admissionId,
                    PatientName = admission.Patient.FullName,
                    AdmissionDate = admission.AdmissionDate
                };

                return View(viewModel);
            }

            [HttpPost]
            public async Task<IActionResult> InstructDischarge(InstructDischargeViewModel model)
            {
                if (ModelState.IsValid)
                {
                    var doctorId = int.Parse(User.FindFirst("EmployeeID").Value);
                    await _doctorService.InstructPatientDischargeAsync(model.AdmissionID, doctorId, model.DischargeInstructions);

                    TempData["Success"] = "Discharge instructions written successfully!";
                    return RedirectToAction(nameof(Index));
                }

                return View(model);
            }

            // Respond to Nurse Communication
            [HttpGet]
            public async Task<IActionResult> Communications()
            {
                var doctorId = int.Parse(User.FindFirst("EmployeeID").Value);
                var communications = await _doctorService.GetPendingCommunicationsAsync(doctorId);
                return View(communications);
            }

            [HttpPost]
            public async Task<IActionResult> RespondToCommunication(int communicationId, string response)
            {
                await _doctorService.RespondToNurseCommunicationAsync(communicationId, response);
                TempData["Success"] = "Response sent successfully!";
                return RedirectToAction(nameof(Communications));
            }
        }
    
}
