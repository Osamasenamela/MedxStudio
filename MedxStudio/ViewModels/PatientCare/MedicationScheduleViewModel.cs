using MedxStudio.Models;

namespace MedxStudio.ViewModels.PatientCare
{
    public class MedicationScheduleViewModel
    {
        public List<PatientPrescription> ScheduledMedications { get; set; }
        public Dictionary<int, List<MedicationAdministration>> RecentAdministrations { get; set; }
    }
}
