using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.Doctor
{
    public class WriteInstructionsViewModel
    {
        public int PatientID { get; set; }
        public int AdmissionID { get; set; }
        public string PatientName { get; set; }

        [Required]
        [Display(Name = "Instruction Type")]
        public string InstructionType { get; set; }

        [Required]
        public string Instructions { get; set; }

        [Required]
        public string Priority { get; set; } = "Normal";
    }
}
