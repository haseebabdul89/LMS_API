using System.ComponentModel.DataAnnotations;

namespace Service.ViewModels.User
{
    public class UserViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(22)]
        public string SerialNo { get; set; } = null!;

        [Required]
        [EmailAddress]
        [MaxLength(256)]
        public string UserEmail { get; set; } = null!;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public int RoleId { get; set; }

        [Required]
        public int StatusId { get; set; }

        [Required]
        public int SubscriptionId { get; set; }

        [Required]
        [MaxLength(20)]
        public string ProfileKey { get; set; } = null!;

        public bool IsActive { get; set; }

        public bool IsSignup { get; set; }
    }
}
