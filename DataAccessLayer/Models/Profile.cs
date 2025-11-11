using DataAccessLayer.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models
{
    [Table("Profiles")]
    public class Profile : ISoftDeletable, IAuditable
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("User_Id")]
        public int? UserId { get; set; }

        [Column("First_Name")]
        [MaxLength(1000)]
        public string? FirstName { get; set; }

        [Column("Last_Name")]
        [MaxLength(1000)]
        public string? LastName { get; set; }

        [Column("Pronoun")]
        [MaxLength(1000)]
        public string? Pronoun { get; set; }

        [Column("Headline")]
        public string? Headline { get; set; }

        [Column("Location")]
        public string? Location { get; set; }

        [Column("Bio")]
        public string? Bio { get; set; }

        [Column("Picture_Url")]
        [MaxLength(1000)]
        public string? PictureUrl { get; set; }

        [Column("Postal_Code", TypeName = "decimal(10,0)")]
        public decimal? PostalCode { get; set; }

        [Column("Cover_Url")]
        [MaxLength(1000)]
        public string? CoverUrl { get; set; }

        [Column("Last_Updated_Date", TypeName = "date")]
        public DateTime? LastUpdatedDate { get; set; }

        [Column("Created_Date", TypeName = "date")]
        public DateTime? CreatedDate { get; set; }

        [Column("Email")]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Column("Phone", TypeName = "decimal(15,0)")]
        public decimal? Phone { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}

