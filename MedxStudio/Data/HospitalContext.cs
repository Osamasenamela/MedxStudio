using MedxStudio.Models;
using Microsoft.EntityFrameworkCore;

namespace MedxStudio.Data
{
    public class HospitalContext : DbContext
    {
        public HospitalContext(DbContextOptions options) : base(options)
        {
        }
        // User Management
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }

        // Hospital Infrastructure
        public DbSet<Ward> Wards { get; set; }
        public DbSet<Bed> Beds { get; set; }

        // Medical References
        public DbSet<Allergy> Allergies { get; set; }
        public DbSet<MedicalCondition> MedicalConditions { get; set; }
        public DbSet<Medication> Medications { get; set; }
        public DbSet<Consumable> Consumables { get; set; }

        // Patients
        public DbSet<Patient> Patients { get; set; }
        public DbSet<PatientAllergy> PatientAllergies { get; set; }
        public DbSet<PatientCondition> PatientConditions { get; set; }

        // Admissions
        public DbSet<PatientAdmission> PatientAdmissions { get; set; }
        public DbSet<PatientMovement> PatientMovements { get; set; }

        // Patient Care
        public DbSet<PatientVital> PatientVitals { get; set; }
        public DbSet<PatientTreatment> PatientTreatments { get; set; }

        // Medications
        public DbSet<PatientPrescription> PatientPrescriptions { get; set; }
        public DbSet<MedicationAdministration> MedicationAdministrations { get; set; }

        // Doctor-Patient
        public DbSet<DoctorInstruction> DoctorInstructions { get; set; }
        public DbSet<DoctorVisitSchedule> DoctorVisitSchedule { get; set; }
        public DbSet<DoctorVisit> DoctorVisits { get; set; }

        // Communication
        public DbSet<NurseDoctorCommunication> NurseDoctorCommunication { get; set; }

    // Medical Aid Integration - Temporarily disabled
    // public DbSet<EligibilityCheck> EligibilityChecks { get; set; }
    // public DbSet<ConsentLog> ConsentLogs { get; set; }

    // Medication Wholesaler Integration - Temporarily disabled
    // public DbSet<MedicationOrder> MedicationOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships and constraints here
            base.OnModelCreating(modelBuilder);

            // Example: Configure decimal precision
            modelBuilder.Entity<PatientVital>()
                .Property(p => p.Temperature)
                .HasPrecision(4, 2);

            // Add other model configurations as needed
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.EnableDetailedErrors();
            // Optionally add: optionsBuilder.EnableSensitiveDataLogging(); // Use with caution in production
        }

    }
}

    

