using MedxStudio.Models;
using MedxStudio.Models.DTO;
using MedxStudio.Services.Interfaces;
using MedxStudio.ViewModels.Administration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MedxStudio.Controllers
{
    [Authorize(Policy = "Administrator")]

    public class AdministrationController : Controller
    {
        private readonly IAdministrationService _adminService;

        public AdministrationController(IAdministrationService adminService)
        {
            _adminService = adminService;
        }

        // Dashboard
        public async Task<IActionResult> Index()
        {
            var occupancyData = await _adminService.GetWardOccupancyAsync();
            var lowStockItems = await _adminService.GetLowStockConsumablesAsync();

            var viewModel = new AdminDashboardViewModel
            {
                WardOccupancy = occupancyData,
                LowStockItems = lowStockItems
            };

            return View(viewModel);
        }

        // Ward Management
        public async Task<IActionResult> Wards()
        {
            var wards = await _adminService.GetWardsAsync();
            return View(wards);
        }

        [HttpGet]
        public async Task<IActionResult> CreateWard()
        {
            var employees = await _adminService.GetEmployeesAsync();
            var admins = employees.Where(e => e.User.Role.RoleName == "Ward Admin").ToList();

            var viewModel = new CreateWardViewModel
            {
                AvailableAdmins = admins.Select(a => new SelectListItem
                {
                    Value = a.EmployeeID.ToString(),
                    Text = a.User.FullName
                }).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> CreateWard(CreateWardViewModel model)
        {
            if (ModelState.IsValid)
            {
                var ward = new Ward
                {
                    WardName = model.WardName,
                    WardType = model.WardType,
                    Capacity = model.Capacity,
                    FloorNumber = model.FloorNumber,
                    WardAdminID = model.WardAdminID
                };

                await _adminService.CreateWardAsync(ward);
                TempData["Success"] = "Ward created successfully!";
                return RedirectToAction(nameof(Wards));
            }

            // Reload dropdown data if validation fails
            var employees = await _adminService.GetEmployeesAsync();
            model.AvailableAdmins = employees.Where(e => e.User.Role.RoleName == "Ward Admin")
                .Select(a => new SelectListItem
                {
                    Value = a.EmployeeID.ToString(),
                    Text = a.User.FullName
                }).ToList();

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> CreateBed(int wardId)
        {
            var wards = await _adminService.GetWardsAsync();
            ViewBag.Wards = new SelectList(wards, "WardID", "WardName", wardId);

            var model = new CreateBedViewModel { WardID = wardId };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBed(CreateBedViewModel model)
        {
            if (ModelState.IsValid)
            {
                var bed = new Bed
                {
                    BedNumber = model.BedNumber,
                    WardID = model.WardID,
                    BedType = model.BedType
                };

                await _adminService.CreateBedAsync(bed);
                TempData["Success"] = "Bed created successfully!";
                return RedirectToAction(nameof(Wards));
            }

            var wards = await _adminService.GetWardsAsync();
            ViewBag.Wards = new SelectList(wards, "WardID", "WardName", model.WardID);
            return View(model);
        }

        // Employee Management
        public async Task<IActionResult> Employees()
        {
            var employees = await _adminService.GetEmployeesAsync();
            return View(employees);
        }

        [HttpGet]
        public IActionResult CreateEmployee()
        {
            var viewModel = new CreateEmployeeViewModel
            {
                Username = "",
                Password = "",
                Email = "",
                FirstName = "",
                LastName = "",
                PhoneNumber = "",
                RoleName = "",
                EmployeeNumber = "",
                Department = "",
                Position = "",
                LicenseNumber = "",
                AvailableRoles = new List<SelectListItem>
                {
                    new SelectListItem("Administrator", "Administrator"),
                    new SelectListItem("Ward Admin", "Ward Admin"),
                    new SelectListItem("Doctor", "Doctor"),
                    new SelectListItem("Nurse", "Nurse"),
                    new SelectListItem("Nursing Sister", "Nursing Sister")
                }
            };
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmployee(CreateEmployeeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.AvailableRoles = GetRolesList();
                return View(model);
            }

            try
            {
                var user = new User
                {
                    Username = model.Username,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    PhoneNumber = model.PhoneNumber,
                    PasswordHash = model.Password, // Service will hash this
                    Role = new UserRole { RoleName = model.RoleName } // Temporary for service
                };

                var employee = new Employee
                {
                    EmployeeNumber = model.EmployeeNumber,
                    Department = model.Department,
                    Position = model.Position,
                    LicenseNumber = model.LicenseNumber,
                    HireDate = model.HireDate,
                    Salary = model.Salary
                };

                await _adminService.CreateEmployeeAsync(employee, user);
                TempData["Success"] = "Employee created successfully!";
                return RedirectToAction(nameof(Employees));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error creating employee: " + ex.Message);
                model.AvailableRoles = GetRolesList();
                return View(model);
            }
        }
        private List<SelectListItem> GetRolesList()
        {
            return new List<SelectListItem>
    {
        new SelectListItem("Administrator", "Administrator"),
        new SelectListItem("Ward Admin", "Ward Admin"),
        new SelectListItem("Doctor", "Doctor"),
        new SelectListItem("Nurse", "Nurse"),
        new SelectListItem("Nursing Sister", "Nursing Sister")
    };
        }

        // Consumable Management
        public async Task<IActionResult> Consumables()
        {
            var consumables = await _adminService.GetConsumablesAsync();
            var viewModel = consumables.Select(c => new ConsumableViewModel
            {
                ConsumableID = c.ConsumableID,
                ItemName = c.ItemName,
                ItemType = c.ItemType,
                Unit = c.Unit,
                ReorderLevel = c.ReorderLevel,
                CurrentStock = c.CurrentStock,
                UnitCost = c.UnitCost
            }).ToList();
            return View(viewModel);

        }

        [HttpPost]
        public async Task<IActionResult> UpdateStock(int consumableId, int quantity, string operation)
        {
            await _adminService.UpdateConsumableStockAsync(consumableId, quantity, operation);
            TempData["Success"] = "Stock updated successfully!";
            return RedirectToAction(nameof(Consumables));
        }
        [HttpGet]
        public async Task<IActionResult> GenerateConsumablesReport()
        {
            try
            {
                var consumables = await _adminService.GetConsumablesAsync();
                var lowStockItems = await _adminService.GetLowStockConsumablesAsync();

                var reportData = new ConsumablesReportViewModel
                {
                    GeneratedDate = DateTime.Now,
                    TotalItems = consumables.Count,
                    LowStockItems = lowStockItems.Count,
                    TotalValue = consumables.Sum(c => c.CurrentStock * c.UnitCost),
                    Consumables = consumables.Select(c => new ConsumableReportItem
                    {
                        ItemName = c.ItemName,
                        ItemType = c.ItemType,
                        CurrentStock = c.CurrentStock,
                        ReorderLevel = c.ReorderLevel,
                        Unit = c.Unit,
                        UnitCost = c.UnitCost,
                        TotalValue = c.CurrentStock * c.UnitCost,
                        Status = c.CurrentStock <= c.ReorderLevel ? "Low Stock" : "Good"
                    }).OrderBy(c => c.ItemName).ToList()
                };

                return View(reportData);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error generating report: " + ex.Message;
                return RedirectToAction(nameof(Consumables));
            }
        }

        [HttpGet]
        public async Task<IActionResult> ExportConsumablesReport()
        {
            try
            {
                var consumables = await _adminService.GetConsumablesAsync();

                var csv = new StringBuilder();
                csv.AppendLine("Item Name,Item Type,Current Stock,Reorder Level,Unit,Unit Cost,Total Value,Status");

                foreach (var item in consumables.OrderBy(c => c.ItemName))
                {
                    var totalValue = item.CurrentStock * item.UnitCost;
                    var status = item.CurrentStock <= item.ReorderLevel ? "Low Stock" : "Good";

                    csv.AppendLine($"\"{item.ItemName}\",\"{item.ItemType}\",{item.CurrentStock},{item.ReorderLevel},\"{item.Unit}\",{item.UnitCost:F2},{totalValue:F2},\"{status}\"");
                }

                var bytes = Encoding.UTF8.GetBytes(csv.ToString());
                var fileName = $"Consumables_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                return File(bytes, "text/csv", fileName);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error exporting report: " + ex.Message;
                return RedirectToAction(nameof(Consumables));
            }
        }

        [HttpGet]
        public async Task<IActionResult> GenerateWardOccupancyReport()
        {
            try
            {
                var occupancyData = await _adminService.GetWardOccupancyAsync();

                var reportData = new WardOccupancyReportViewModel
                {
                    GeneratedDate = DateTime.Now,
                    TotalWards = occupancyData.Count,
                    TotalCapacity = occupancyData.Sum(w => w.Capacity),
                    TotalOccupied = occupancyData.Sum(w => w.CurrentOccupancy),
                    OverallOccupancyRate = occupancyData.Sum(w => w.Capacity) > 0
                        ? (decimal)occupancyData.Sum(w => w.CurrentOccupancy) / occupancyData.Sum(w => w.Capacity) * 100
                        : 0,
                    WardData = occupancyData.OrderBy(w => w.WardName).ToList()
                };

                return View(reportData);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error generating ward occupancy report: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

    }


    public class AdminDashboardViewModel
    {
        public List<WardOccupancyDto> WardOccupancy { get; set; }
        public List<Consumable> LowStockItems { get; set; }
    }

    public class CreateBedViewModel
    {
        [Required]
        [Display(Name = "Bed Number")]
        public string BedNumber { get; set; }

        [Required]
        [Display(Name = "Ward")]
        public int WardID { get; set; }

        [Display(Name = "Bed Type")]
        public string BedType { get; set; }
    }


}  



    
