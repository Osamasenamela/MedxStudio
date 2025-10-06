using System.Diagnostics;
using System.Security.Claims;
using MedxStudio.Models;
using MedxStudio.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MedxStudio.ViewModels;

namespace MedxStudio.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAdministrationService _adminService;
        private readonly IPatientManagementService _patientService;

        public HomeController(IAdministrationService adminService,
                            IPatientManagementService patientService)
        {
            _adminService = adminService;
            _patientService = patientService;
        }

        public IActionResult Index()
        {
            return RedirectToAction(nameof(Dashboard));
        }

        public async Task<IActionResult> Dashboard()
        {
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

            switch (userRole)
            {
                case "Administrator":
                    return RedirectToAction("Index", "Administration");
                case "Ward Admin":
                    return RedirectToAction("Index", "PatientManagement");
                case "Doctor":
                    return RedirectToAction("Index", "Doctor");
                case "Nurse":
                case "Nursing Sister":
                    return RedirectToAction("Index", "PatientCare");
                default:
                    return View("UnauthorizedRole");
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
        
    }
}

