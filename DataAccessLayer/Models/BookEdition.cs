using DataAccessLayer.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models
{
    [Table("BookEditions")]
    public class BookEdition : ISoftDeletable, IAuditable
    {
        [Key]
        [Column("EditionId")]
        public int EditionId { get; set; }

        [Column("BookId")]
        public int? BookId { get; set; }

        [Column("EditionNumber")]
        public int? EditionNumber { get; set; }

        [Column("PublishedYear")]
        public int? PublishedYear { get; set; }

        [Column("Notes")]
        public string? Notes { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        // Navigation properties
        [ForeignKey("BookId")]
        public virtual Book? Book { get; set; }
    }
}

