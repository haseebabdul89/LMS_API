using System.ComponentModel.DataAnnotations;

namespace Service.ViewModels.Author
{
    public class AuthorRequestDto
    {
        public int AuthorId { get; set; }
        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = null!;

        [MaxLength(1000)]
        public string? Bio { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(50)]
        public string? Country { get; set; }
    }
}
