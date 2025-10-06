using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    [Table("MedicalConditions")]
    public class MedicalCondition
    {
        [Key]
        public int ConditionID { get; set; }

        [Required, StringLength(100)]
        public string ConditionName { get; set; }

        [StringLength(50)]
        public string ConditionType { get; set; }

        [StringLength(10)]
        public string ICD10Code { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual ICollection<PatientCondition> PatientConditions { get; set; }
    }
}
