using DataAccessLayer.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models
{
    [Table("Authors")]
    public class Author : ISoftDeletable, IAuditable
    {
        [Key]
        [Column("AuthorId")]
        public int AuthorId { get; set; }

        [Required]
        [Column("FullName")]
        [MaxLength(200)]
        public string FullName { get; set; } = null!;

        [Column("Bio")]
        public string? Bio { get; set; }

        [Column("DateOfBirth", TypeName = "date")]
        public DateTime? DateOfBirth { get; set; }

        [Column("Country")]
        [MaxLength(50)]
        public string? Country { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        // Navigation properties
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}

