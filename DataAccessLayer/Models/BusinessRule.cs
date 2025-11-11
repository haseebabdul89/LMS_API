using DataAccessLayer.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models
{
    [Table("BusinessRules")]
    public class BusinessRule : ISoftDeletable, IAuditable
    {
        [Key]
        [Column("RuleId")]
        public int RuleId { get; set; }

        [Required]
        [Column("RuleName")]
        [MaxLength(200)]
        public string RuleName { get; set; } = null!;

        [Column("Description")]
        public string? Description { get; set; }

        [Column("Criteria")]
        [MaxLength(500)]
        public string? Criteria { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}

