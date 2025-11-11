using DataAccessLayer.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models
{
    [Table("Books")]
    public class Book : ISoftDeletable, IAuditable
    {
        [Key]
        [Column("BookId")]
        public int BookId { get; set; }

        [Required]
        [Column("Title")]
        [MaxLength(200)]
        public string Title { get; set; } = null!;

        [Column("ISBN")]
        [MaxLength(50)]
        public string? ISBN { get; set; }

        [Required]
        [Column("AuthorId")]
        public int AuthorId { get; set; }

        [Required]
        [Column("PublisherId")]
        public int PublisherId { get; set; }

        [Column("EditionId")]
        public int? EditionId { get; set; }

        [Column("PublishedDate", TypeName = "date")]
        public DateTime? PublishedDate { get; set; }

        [Column("Price", TypeName = "decimal(10,2)")]
        public decimal? Price { get; set; }

        [Column("NoOfCopies")]
        public int NoOfCopies { get; set; }

        [Column("Volume")]
        [MaxLength(50)]
        public string? Volume { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        // Navigation properties
        [ForeignKey("AuthorId")]
        public virtual Author Author { get; set; } = null!;

        [ForeignKey("PublisherId")]
        public virtual Publisher Publisher { get; set; } = null!;

        [ForeignKey("EditionId")]
        public virtual BookEdition? BookEdition { get; set; }

        public virtual ICollection<BookEdition> BookEditions { get; set; } = new List<BookEdition>();
        public virtual ICollection<BookAssignment> BookAssignments { get; set; } = new List<BookAssignment>();
    }
}

