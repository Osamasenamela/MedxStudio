using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class UserRole
    {
        [Key]
        public int RoleID { get; set; }

        [Required, StringLength(50)]
        public string RoleName { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public ICollection<User> Users { get; set; }
    }
}
