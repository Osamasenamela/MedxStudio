using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
   
    
        [Table("Allergies")]
        public class Allergy
        {
            [Key]
            public int AllergyID { get; set; }

            [Required, StringLength(100)]
            public string AllergyName { get; set; }

            [StringLength(50)]
            public string AllergyType { get; set; }

            [StringLength(20)]
            public string Severity { get; set; }

            [StringLength(255)]
            public string Description { get; set; }

            public bool IsActive { get; set; } = true;

            public virtual ICollection<PatientAllergy> PatientAllergies { get; set; }
        }
    
}
