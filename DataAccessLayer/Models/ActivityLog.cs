using DataAccessLayer.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models
{
    [Table("ActivityLog")]
    public class ActivityLog : ISoftDeletable, IAuditable
    {
        [Key]
        [Column("Id")]
        public long Id { get; set; }

        [Column("Type")]
        public string? Type { get; set; }

        [Column("ResourceName")]
        public string? ResourceName { get; set; }

        [Column("Activity")]
        public string? Activity { get; set; }

        [Column("ParamList")]
        public string? ParamList { get; set; }

        [Column("UserId")]
        public int? UserId { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        [Column("CreatedBy")]
        public long? CreatedBy { get; set; }

        [Column("ModifiedBy")]
        public long? ModifiedBy { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}
