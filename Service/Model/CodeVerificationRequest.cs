using System.ComponentModel.DataAnnotations;

namespace Service.Model
{
    public class CodeVerificationRequest
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        [MaxLength(256)]
        public string email { get; set; } = null!;

        [Required(ErrorMessage = "Verification code is required.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Verification code must be of 6 characters.")]
        public string verificationCode { get; set; } = null!;
        [Required]
        public string verificationType { get; set; } = null!;
    }
}
