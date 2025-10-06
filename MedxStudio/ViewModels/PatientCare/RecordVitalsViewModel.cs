using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.PatientCare
{
    public class RecordVitalsViewModel
    {
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public string PatientName { get; set; }

        [Display(Name = "Systolic BP")]
        [Range(70, 250)]
        public int? BloodPressureSystolic { get; set; }

        [Display(Name = "Diastolic BP")]
        [Range(40, 150)]
        public int? BloodPressureDiastolic { get; set; }

        [Display(Name = "Temperature (°C)")]
        [Range(35.0, 45.0)]
        public decimal? Temperature { get; set; }

        [Display(Name = "Heart Rate")]
        [Range(30, 200)]
        public int? HeartRate { get; set; }

        [Display(Name = "Respiratory Rate")]
        [Range(8, 60)]
        public int? RespiratoryRate { get; set; }

        [Display(Name = "Oxygen Saturation (%)")]
        [Range(70.0, 100.0)]
        public decimal? OxygenSaturation { get; set; }

        [Display(Name = "Blood Sugar")]
        [Range(2.0, 30.0)]
        public decimal? BloodSugar { get; set; }

        [Display(Name = "Weight (kg)")]
        [Range(0.5, 300.0)]
        public decimal? Weight { get; set; }

        [Display(Name = "Height (cm)")]
        [Range(30.0, 250.0)]
        public decimal? Height { get; set; }

        public string Notes { get; set; }
    }
}
