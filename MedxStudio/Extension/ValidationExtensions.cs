using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Extension
{
    public class ValidationExtensions
    {
        public class FutureDateAttribute : ValidationAttribute
        {
            public override bool IsValid(object value)
            {
                if (value is DateTime date)
                {
                    return date > DateTime.Now;
                }
                return true; // Allow null values
            }

            public override string FormatErrorMessage(string name)
            {
                return $"{name} must be a future date.";
            }
        }

        public class PastDateAttribute : ValidationAttribute
        {
            public override bool IsValid(object value)
            {
                if (value is DateTime date)
                {
                    return date <= DateTime.Now;
                }
                return true; // Allow null values
            }

            public override string FormatErrorMessage(string name)
            {
                return $"{name} cannot be a future date.";
            }
        }

        public class ValidBloodPressureAttribute : ValidationAttribute
        {
            public override bool IsValid(object value)
            {
                // Custom validation for blood pressure ranges
                if (value is int bp)
                {
                    return bp >= 50 && bp <= 250;
                }
                return true;
            }
        }
    }
}
