using MedxStudio.Models;

namespace MedxStudio.ViewModels.PatientCare
{
    public class ViewVitalsViewModel
    {
        public Patient Patient { get; set; }
        public List<PatientVital> Vitals { get; set; }
    }
}
