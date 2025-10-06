using MedxStudio.Models;
using MedxStudio.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedxStudio.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PatientApiController : ControllerBase
    {
        private readonly IPatientManagementService _patientService;
        private readonly IPatientCareService _careService;

        public PatientApiController(IPatientManagementService patientService,
                                  IPatientCareService careService)
        {
            _patientService = patientService;
            _careService = careService;
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchPatients(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return BadRequest("Search term is required");

            var results = await _patientService.SearchPatientsAsync(term);
            return Ok(results);
        }

        [HttpGet("{patientId}/vitals")]
        public async Task<IActionResult> GetPatientVitals(int patientId, int? admissionId = null, int days = 7)
        {
            var vitals = await _careService.GetPatientVitalsAsync(patientId, admissionId, days);
            return Ok(vitals);
        }

        [HttpGet("beds/available")]
        public async Task<IActionResult> GetAvailableBeds(int? wardId = null)
        {
            // This would require access to administration service
            return Ok(new { message = "Available beds endpoint" });
        }

        [HttpPost("{patientId}/vitals")]
        [Authorize(Roles = "Nurse")]
        public async Task<IActionResult> RecordVitals(int patientId, [FromBody] PatientVital vitals)
        {
            vitals.PatientID = patientId;
            vitals.RecordedByID = int.Parse(User.FindFirst("EmployeeID").Value);

            var vitalId = await _careService.RecordPatientVitalsAsync(vitals);
            return Ok(new { VitalId = vitalId });
        }
    }
}

