using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    [Table("Consumables")]
    public class Consumable
    {
        [Key]
        public int ConsumableID { get; set; }

        [Required, StringLength(100)]
        public string ItemName { get; set; }

        [StringLength(50)]
        public string ItemType { get; set; }

        [StringLength(20)]
        public string Unit { get; set; }

        public int ReorderLevel { get; set; }
        public int CurrentStock { get; set; } = 0;

        [Column(TypeName = "decimal(10,2)")]
        public decimal UnitCost { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
