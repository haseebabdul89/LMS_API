using System.ComponentModel.DataAnnotations;

namespace Service.Model
{
    public class SignupRequest
    {
        [Required]
        [StringLength(30, MinimumLength = 20, ErrorMessage = "Serial must be at least 20 characters long.")]
        public string serialNumber { get; set; }
        [Required]
        public string email { get; set; }
        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long.")]
        public string password { get; set; }

    }
}
