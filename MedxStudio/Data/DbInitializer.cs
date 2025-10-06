using MedxStudio.Models;
using Microsoft.AspNetCore.Identity;

namespace MedxStudio.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(HospitalContext context, IServiceProvider serviceProvider)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Check if data already exists
            if (context.Users.Any())
                return; // Database has been seeded

            var passwordHasher = new PasswordHasher<User>();

            // Seed Roles
            var roles = new[]
            {
                new UserRole { RoleName = "Administrator", Description = "System administrator" },
                new UserRole { RoleName = "Ward Admin", Description = "Ward administrator" },
                new UserRole { RoleName = "Doctor", Description = "Medical doctor" },
                new UserRole { RoleName = "Nurse", Description = "Registered nurse" },
                new UserRole { RoleName = "Nursing Sister", Description = "Senior nurse" },
                new UserRole { RoleName = "Patient", Description = "Hospital patient" }
            };

            context.UserRoles.AddRange(roles);
            await context.SaveChangesAsync();

            // Seed Default Users
            var adminRole = context.UserRoles.First(r => r.RoleName == "Administrator");
            var wardAdminRole = context.UserRoles.First(r => r.RoleName == "Ward Admin");
            var doctorRole = context.UserRoles.First(r => r.RoleName == "Doctor");
            var nurseRole = context.UserRoles.First(r => r.RoleName == "Nurse");
            var nursingSisterRole = context.UserRoles.First(r => r.RoleName == "Nursing Sister");

            var users = new[]
            {
                new User
                {
                    Username = "admin",
                    PasswordHash = passwordHasher.HashPassword(new User(), "admin123"),
                    Email = "admin@hospital.com",
                    FirstName = "System",
                    LastName = "Administrator",
                    RoleID = adminRole.RoleID
                },
                new User
                {
                    Username = "wardadmin",
                    PasswordHash = passwordHasher.HashPassword(new User(), "ward123"),
                    Email = "ward@hospital.com",
                    FirstName = "Ward",
                    LastName = "Administrator",
                    RoleID = wardAdminRole.RoleID
                },
                new User
                {
                    Username = "doctor",
                    PasswordHash = passwordHasher.HashPassword(new User(), "doc123"),
                    Email = "doctor@hospital.com",
                    FirstName = "Dr Osama",
                    LastName = "Senamela",
                    RoleID = doctorRole.RoleID
                },
                new User
                {
                    Username = "nurse",
                    PasswordHash = passwordHasher.HashPassword(new User(), "nurse123"),
                    Email = "nurse@hospital.com",
                    FirstName = "Mary",
                    LastName = "Johnson",
                    RoleID = nurseRole.RoleID
                },
                new User
                {
                    Username = "sister",
                    PasswordHash = passwordHasher.HashPassword(new User(), "sister123"),
                    Email = "sister@hospital.com",
                    FirstName = "Linda",
                    LastName = "Brown",
                    RoleID = nursingSisterRole.RoleID
                }
            };

            context.Users.AddRange(users);
            await context.SaveChangesAsync();

            // Seed Employees
            var employees = new[]
            {
                new Employee
                {
                    UserID = users[0].UserID,
                    EmployeeNumber = "EMP001",
                    Department = "Administration",
                    Position = "System Administrator",
                    HireDate = DateTime.Now.AddYears(-2)
                },
                new Employee
                {
                    UserID = users[1].UserID,
                    EmployeeNumber = "EMP002",
                    Department = "Patient Management",
                    Position = "Ward Administrator",
                    HireDate = DateTime.Now.AddYears(-1)
                },
                new Employee
                {
                    UserID = users[2].UserID,
                    EmployeeNumber = "DOC001",
                    Department = "Internal Medicine",
                    Position = "Senior Doctor",
                    LicenseNumber = "MD12345",
                    HireDate = DateTime.Now.AddYears(-5)
                },
                new Employee
                {
                    UserID = users[3].UserID,
                    EmployeeNumber = "NUR001",
                    Department = "General Care",
                    Position = "Registered Nurse",
                    LicenseNumber = "RN12345",
                    HireDate = DateTime.Now.AddYears(-3)
                },
                new Employee
                {
                    UserID = users[4].UserID,
                    EmployeeNumber = "SIS001",
                    Department = "Medication Management",
                    Position = "Nursing Sister",
                    LicenseNumber = "NS12345",
                    HireDate = DateTime.Now.AddYears(-4)
                }
            };

            context.Employees.AddRange(employees);
            await context.SaveChangesAsync();

            // Seed Basic Hospital Data
            await SeedHospitalDataAsync(context);
        }

        private static async Task SeedHospitalDataAsync(HospitalContext context)
        {
            // Seed Wards
            var wards = new[]
            {
                new Ward { WardName = "ICU Ward", WardType = "ICU", Capacity = 20, FloorNumber = 3 },
                new Ward { WardName = "General Ward A", WardType = "General", Capacity = 40, FloorNumber = 1 },
                new Ward { WardName = "General Ward B", WardType = "General", Capacity = 40, FloorNumber = 1 },
                new Ward { WardName = "Pediatric Ward", WardType = "Pediatric", Capacity = 25, FloorNumber = 2 },
                new Ward { WardName = "Maternity Ward", WardType = "Maternity", Capacity = 30, FloorNumber = 2 }
            };

            context.Wards.AddRange(wards);
            await context.SaveChangesAsync();

            // Seed Common Allergies
            var allergies = new[]
            {
                new Allergy { AllergyName = "Penicillin", AllergyType = "Drug", Severity = "Severe" },
                new Allergy { AllergyName = "Peanuts", AllergyType = "Food", Severity = "Severe" },
                new Allergy { AllergyName = "Latex", AllergyType = "Environmental", Severity = "Moderate" },
                new Allergy { AllergyName = "Aspirin", AllergyType = "Drug", Severity = "Mild" },
                new Allergy { AllergyName = "Shellfish", AllergyType = "Food", Severity = "Severe" }
            };

            context.Allergies.AddRange(allergies);
            await context.SaveChangesAsync();

            // Seed Common Medications
            var medications = new[]
            {
                new Medication { MedicationName = "Paracetamol", GenericName = "Acetaminophen", Dosage = "500", Unit = "mg", MedicationType = "Oral" },
                new Medication { MedicationName = "Insulin", GenericName = "Human Insulin", Dosage = "10", Unit = "units", MedicationType = "Injectable" },
                new Medication { MedicationName = "Amoxicillin", GenericName = "Amoxicillin", Dosage = "250", Unit = "mg", MedicationType = "Oral" },
                new Medication { MedicationName = "Morphine", GenericName = "Morphine Sulfate", Dosage = "10", Unit = "mg", MedicationType = "Injectable" },
                new Medication { MedicationName = "Ibuprofen", GenericName = "Ibuprofen", Dosage = "400", Unit = "mg", MedicationType = "Oral" }
            };

            context.Medications.AddRange(medications);
            await context.SaveChangesAsync();

            // Seed Medical Conditions
            var conditions = new[]
            {
                new MedicalCondition { ConditionName = "Hypertension", ConditionType = "Chronic", ICD10Code = "I10" },
                new MedicalCondition { ConditionName = "Type 2 Diabetes", ConditionType = "Chronic", ICD10Code = "E11" },
                new MedicalCondition { ConditionName = "Asthma", ConditionType = "Chronic", ICD10Code = "J45" },
                new MedicalCondition { ConditionName = "Pneumonia", ConditionType = "Acute", ICD10Code = "J18" },
                new MedicalCondition { ConditionName = "Heart Disease", ConditionType = "Chronic", ICD10Code = "I25" }
            };

            context.MedicalConditions.AddRange(conditions);
            await context.SaveChangesAsync();

            // Seed Consumables
            var consumables = new[]
            {
                new Consumable { ItemName = "Disposable Syringes", ItemType = "Medical Device", Unit = "piece", ReorderLevel = 100, CurrentStock = 500, UnitCost = 0.50m },
                new Consumable { ItemName = "Bandages", ItemType = "Medical Supply", Unit = "roll", ReorderLevel = 50, CurrentStock = 200, UnitCost = 2.00m },
                new Consumable { ItemName = "Latex Gloves", ItemType = "Protective Equipment", Unit = "pair", ReorderLevel = 200, CurrentStock = 1000, UnitCost = 0.25m },
                new Consumable { ItemName = "IV Bags", ItemType = "Medical Supply", Unit = "bag", ReorderLevel = 30, CurrentStock = 150, UnitCost = 5.00m },
                new Consumable { ItemName = "Gauze Pads", ItemType = "Medical Supply", Unit = "piece", ReorderLevel = 100, CurrentStock = 300, UnitCost = 0.75m }
            };

            context.Consumables.AddRange(consumables);
            await context.SaveChangesAsync();
        }
    }
}


