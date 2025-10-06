using MedxStudio.Models.DTO;
using MedxStudio.Models;
using FluentValidation;

namespace MedxStudio.Validation
{
    public class ModelValidators
    {
        public class PatientAdmissionValidator : AbstractValidator<PatientAdmissionRequest>
        {
            public PatientAdmissionValidator()
            {
                RuleFor(x => x.PatientNumber)
                    .NotEmpty().WithMessage("Patient number is required")
                    .Matches(@"^P\d{6}$").WithMessage("Patient number must be in format P123456");

                RuleFor(x => x.FirstName)
                    .NotEmpty().WithMessage("First name is required")
                    .MaximumLength(50);

                RuleFor(x => x.LastName)
                    .NotEmpty().WithMessage("Last name is required")
                    .MaximumLength(50);

                RuleFor(x => x.DateOfBirth)
                    .NotEmpty().WithMessage("Date of birth is required")
                    .Must(BeAValidAge).WithMessage("Patient must be between 0 and 120 years old");

                RuleFor(x => x.PhoneNumber)
                    .Matches(@"^\+?[\d\s\-\(\)]{10,15}$")
                    .When(x => !string.IsNullOrEmpty(x.PhoneNumber))
                    .WithMessage("Invalid phone number format");

                RuleFor(x => x.BedID)
                    .GreaterThan(0).WithMessage("Please select a valid bed");

                RuleFor(x => x.AdmittingDoctorID)
                    .GreaterThan(0).WithMessage("Please select an admitting doctor");

                RuleFor(x => x.AdmissionReason)
                    .NotEmpty().WithMessage("Admission reason is required")
                    .MaximumLength(255);
            }

            private bool BeAValidAge(DateTime dateOfBirth)
            {
                var age = DateTime.Today.Year - dateOfBirth.Year;
                if (dateOfBirth.Date > DateTime.Today.AddYears(-age))
                    age--;

                return age >= 0 && age <= 120;
            }
        }

        public class PatientVitalValidator : AbstractValidator<PatientVital>
        {
            public PatientVitalValidator()
            {
                RuleFor(x => x.BloodPressureSystolic)
                    .InclusiveBetween(70, 250)
                    .When(x => x.BloodPressureSystolic.HasValue)
                    .WithMessage("Systolic blood pressure must be between 70 and 250 mmHg");

                RuleFor(x => x.BloodPressureDiastolic)
                    .InclusiveBetween(40, 150)
                    .When(x => x.BloodPressureDiastolic.HasValue)
                    .WithMessage("Diastolic blood pressure must be between 40 and 150 mmHg");

                RuleFor(x => x.Temperature)
                    .InclusiveBetween(35.0m, 45.0m)
                    .When(x => x.Temperature.HasValue)
                    .WithMessage("Temperature must be between 35°C and 45°C");

                RuleFor(x => x.HeartRate)
                    .InclusiveBetween(30, 200)
                    .When(x => x.HeartRate.HasValue)
                    .WithMessage("Heart rate must be between 30 and 200 bpm");

                RuleFor(x => x.RespiratoryRate)
                    .InclusiveBetween(8, 60)
                    .When(x => x.RespiratoryRate.HasValue)
                    .WithMessage("Respiratory rate must be between 8 and 60 breaths per minute");

                RuleFor(x => x.OxygenSaturation)
                    .InclusiveBetween(70.0m, 100.0m)
                    .When(x => x.OxygenSaturation.HasValue)
                    .WithMessage("Oxygen saturation must be between 70% and 100%");

                // Cross-field validation for blood pressure
                RuleFor(x => x)
                    .Must(HaveValidBloodPressure)
                    .When(x => x.BloodPressureSystolic.HasValue && x.BloodPressureDiastolic.HasValue)
                    .WithMessage("Systolic pressure must be higher than diastolic pressure");
            }

            private bool HaveValidBloodPressure(PatientVital vital)
            {
                if (vital.BloodPressureSystolic.HasValue && vital.BloodPressureDiastolic.HasValue)
                {
                    return vital.BloodPressureSystolic > vital.BloodPressureDiastolic;
                }
                return true;
            }
        }
    }
}
