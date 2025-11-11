using System.ComponentModel.DataAnnotations;

namespace Service.Model
{
    public class PasswordUpdateRequest
    {
        [Required]
        public string email { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        public string oldPassword { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        public string newPassword { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        [Compare("newPassword", ErrorMessage = "Passwords do not match.")]
        public string confirmPassword { get; set; }
    }
}
