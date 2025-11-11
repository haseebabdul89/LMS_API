using System.ComponentModel.DataAnnotations;

namespace Service.Model
{
    public class LoginRequest
    {
        [Required]
        public string username { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        public string password { get; set; }

    }
}
