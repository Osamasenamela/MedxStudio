using MedxStudio.Models;
using MedxStudio.Models.DTO;

namespace MedxStudio.Services.Interfaces
{
    public interface IAdministrationService
    {
        // Ward Management
        Task<int> CreateWardAsync(Ward ward);
        Task<int> CreateBedAsync(Bed bed);
        Task<List<Bed>> GetAvailableBedsAsync(int? wardId = null);
        Task<List<Ward>> GetWardsAsync();

        // Employee Management
        Task<int> CreateEmployeeAsync(Employee employee, User user);
        Task<List<Employee>> GetEmployeesAsync();
        Task<Employee> GetEmployeeByIdAsync(int employeeId);

        // Consumable Management
        Task UpdateConsumableStockAsync(int consumableId, int quantity, string operation);
        Task<List<Consumable>> GetLowStockConsumablesAsync();
        Task<List<Consumable>> GetConsumablesAsync();

        // Statistics
        Task<List<WardOccupancyDto>> GetWardOccupancyAsync(int? wardId = null);
        Task<decimal> GetMonthlyRevenueAsync();
    }
}
