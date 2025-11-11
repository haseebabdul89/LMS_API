using DataAccessLayer.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models
{
    [Table("Publishers")]
    public class Publisher : ISoftDeletable, IAuditable
    {
        [Key]
        [Column("PublisherId")]
        public int PublisherId { get; set; }

        [Required]
        [Column("Name")]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [Column("Address")]
        [MaxLength(255)]
        public string? Address { get; set; }

        [Column("City")]
        [MaxLength(100)]
        public string? City { get; set; }

        [Column("PostalCode")]
        [MaxLength(20)]
        public string? PostalCode { get; set; }

        [Column("Lane")]
        [MaxLength(100)]
        public string? Lane { get; set; }

        [Column("Country")]
        [MaxLength(50)]
        public string? Country { get; set; }

        [Column("ContactNo")]
        [MaxLength(50)]
        public string? ContactNo { get; set; }

        [Column("ContactEmail")]
        [MaxLength(100)]
        public string? ContactEmail { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        // Navigation properties
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}

