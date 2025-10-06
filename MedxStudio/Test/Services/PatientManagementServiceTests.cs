using MedxStudio.Data;
using MedxStudio.Models.DTO;
using MedxStudio.Models;
using MedxStudio.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MedxStudio.Test.Services
{
    
    
        public class PatientManagementServiceTests : IDisposable
        {
            private readonly HospitalContext _context;
            private readonly PatientManagementService _service;

            public PatientManagementServiceTests()
            {
                var options = new DbContextOptionsBuilder<HospitalContext>()
                    .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                    .Options;

                _context = new HospitalContext(options);
                _service = new PatientManagementService(_context);

                SeedTestData();
            }

            [Fact]
            public async Task AdmitPatientAsync_WithValidData_ShouldCreateAdmission()
            {
                // Arrange
                var request = new PatientAdmissionRequest
                {
                    PatientNumber = "P123456",
                    FirstName = "John",
                    LastName = "Doe",
                    DateOfBirth = DateTime.Now.AddYears(-30),
                    Gender = "Male",
                    BedID = 1,
                    AdmittingDoctorID = 1,
                    AdmissionReason = "Test admission",
                    AdmissionType = "Emergency",
                    WardAdminID = 1
                };

                // Act
                var admissionId = await _service.AdmitPatientAsync(request);

                // Assert
                Assert.True(admissionId > 0);

                var admission = await _context.PatientAdmissions
                    .FirstOrDefaultAsync(a => a.AdmissionID == admissionId);

                Assert.NotNull(admission);
                Assert.Equal("Active", admission.Status);
            }

            [Fact]
            public async Task SearchPatientsAsync_WithValidTerm_ShouldReturnResults()
            {
                // Arrange
                var searchTerm = "John";

                // Act
                var results = await _service.SearchPatientsAsync(searchTerm);

                // Assert
                Assert.NotEmpty(results);
                Assert.Contains(results, r => r.PatientName.Contains(searchTerm));
            }

            private void SeedTestData()
            {
                // Add test data
                var ward = new Ward { WardID = 1, WardName = "Test Ward", Capacity = 10 };
                var bed = new Bed { BedID = 1, BedNumber = "T01", WardID = 1 };
                var role = new UserRole { RoleID = 1, RoleName = "Doctor" };
                var user = new User { UserID = 1, Username = "testdoc", FirstName = "Test", LastName = "Doctor", RoleID = 1 };
                var employee = new Employee { EmployeeID = 1, UserID = 1, EmployeeNumber = "EMP001" };

                _context.Wards.Add(ward);
                _context.Beds.Add(bed);
                _context.UserRoles.Add(role);
                _context.Users.Add(user);
                _context.Employees.Add(employee);
                _context.SaveChanges();
            }

            public void Dispose()
            {
                _context.Dispose();
            }
        }
}
