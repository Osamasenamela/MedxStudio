using MedxStudio.Models;

namespace MedxStudio.ViewModels.PatientCare
{
    public class ViewInstructionsViewModel
    {
        public Patient Patient { get; set; }
        public List<DoctorInstruction> Instructions { get; set; }
    }
}
