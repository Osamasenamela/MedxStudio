using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MedxStudio.ViewModels.Administration
{
    public class CreateWardViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Ward Name")]
        public string WardName { get; set; }

        [StringLength(50)]
        [Display(Name = "Ward Type")]
        public string WardType { get; set; }

        [Required]
        [Range(1, 200)]
        public int Capacity { get; set; }

        [Display(Name = "Floor Number")]
        public int? FloorNumber { get; set; }

        [Display(Name = "Ward Administrator")]
        public int? WardAdminID { get; set; }

        public List<SelectListItem> AvailableAdmins { get; set; } = new();
    }
}
