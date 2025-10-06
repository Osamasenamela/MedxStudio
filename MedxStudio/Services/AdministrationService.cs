using MedxStudio.Data;
using MedxStudio.Models.DTO;
using MedxStudio.Models;
using MedxStudio.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace MedxStudio.Services
{
    public class AdministrationService: IAdministrationService
    {
        private readonly HospitalContext _context;
        private readonly ICustomAuthenticationService _authService;

        public AdministrationService(HospitalContext context, ICustomAuthenticationService authService)
        {
            _context = context;
            _authService = authService;
        }

        // Ward Management
        public async Task<int> CreateWardAsync(Ward ward)
        {
            _context.Wards.Add(ward);
            await _context.SaveChangesAsync();
            return ward.WardID;
        }

        public async Task<int> CreateBedAsync(Bed bed)
        {
            _context.Beds.Add(bed);
            await _context.SaveChangesAsync();
            return bed.BedID;
        }

        public async Task<List<Bed>> GetAvailableBedsAsync(int? wardId = null)
        {
            var query = _context.Beds
                .Include(b => b.Ward)
                .Where(b => !b.IsOccupied && b.IsActive);

            if (wardId.HasValue)
                query = query.Where(b => b.WardID == wardId);

            return await query.OrderBy(b => b.Ward.WardName).ThenBy(b => b.BedNumber).ToListAsync();
        }

        public async Task<List<Ward>> GetWardsAsync()
        {
            return await _context.Wards
                .Include(w => w.WardAdmin)
                .ThenInclude(wa => wa.User)
                .Include(w => w.Beds)
                .Where(w => w.IsActive)
                .OrderBy(w => w.WardName)
                .ToListAsync();
        }

        // Employee Management
        public async Task<int> CreateEmployeeAsync(Employee employee, User user)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Hash password
                var passwordHasher = new PasswordHasher<User>();
                user.PasswordHash = passwordHasher.HashPassword(user, user.PasswordHash);

                // Get role ID
                string roleName = user.Role?.RoleName ?? "";
                var role = await _context.UserRoles.FirstOrDefaultAsync(r => r.RoleName == roleName);
                if (role == null)
                    throw new ArgumentException($"Invalid role: {roleName}");

                user.RoleID = role.RoleID;
                user.Role = null;

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                employee.UserID = user.UserID;
                _context.Employees.Add(employee);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
                return employee.EmployeeID;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<Employee>> GetEmployeesAsync()
        {
            return await _context.Employees
                .Include(e => e.User)
                .ThenInclude(u => u.Role)
                .Where(e => e.IsActive)
                .OrderBy(e => e.User.LastName)
                .ToListAsync();
        }

        public async Task<Employee> GetEmployeeByIdAsync(int employeeId)
        {
            return await _context.Employees
                .Include(e => e.User)
                .ThenInclude(u => u.Role)
                .FirstOrDefaultAsync(e => e.EmployeeID == employeeId);
        }

        // Consumable Management
        public async Task UpdateConsumableStockAsync(int consumableId, int quantity, string operation)
        {
            var consumable = await _context.Consumables.FindAsync(consumableId);
            if (consumable != null)
            {
                if (operation.ToUpper() == "ADD")
                    consumable.CurrentStock += quantity;
                else if (operation.ToUpper() == "SUBTRACT")
                    consumable.CurrentStock = Math.Max(0, consumable.CurrentStock - quantity);

                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Consumable>> GetLowStockConsumablesAsync()
        {
            return await _context.Consumables
                .Where(c => c.CurrentStock <= c.ReorderLevel && c.IsActive)
                .OrderBy(c => c.CurrentStock - c.ReorderLevel)
                .ToListAsync();
        }

        public async Task<List<Consumable>> GetConsumablesAsync()
        {
            return await _context.Consumables
                .Where(c => c.IsActive)
                .OrderBy(c => c.ItemName)
                .ToListAsync();
        }

        // Statistics
        public async Task<List<WardOccupancyDto>> GetWardOccupancyAsync(int? wardId = null)
        {
            var query = _context.Wards
                .Where(w => w.IsActive);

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

        public async Task<decimal> GetMonthlyRevenueAsync()
        {
            // This would calculate actual revenue from billing
            // For now, return a mock value based on clinic count
            var clinicCount = 50; // This would be dynamic
            var averageRevenuePerClinic = 15000m; // R15,000 per clinic per month
            
            return clinicCount * averageRevenuePerClinic;
        }
    }
}

