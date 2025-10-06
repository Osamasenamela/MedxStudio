using MedxStudio.Models;

namespace MedxStudio.ViewModels.Doctor
{
    public class DoctorDashboardViewModel
    {
        public List<Patient> Patients { get; set; }
        public List<NurseDoctorCommunication> PendingCommunications { get; set; }
        public List<DoctorVisitSchedule> TodaySchedule { get; set; }
    }
}
