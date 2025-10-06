using System.ComponentModel.DataAnnotations;

namespace MedxStudio.Models
{
    public class AuthenticationResult
    {
        [Key]
        public bool IsSuccess { get; set; }
        public string Token { get; set; }
        public string UserId { get; set; }
        public string ErrorMessage { get; set; }
        public DateTime? ExpiresAt { get; set; }
    }
}
