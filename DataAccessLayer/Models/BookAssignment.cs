using DataAccessLayer.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models
{
    [Table("BookAssignment")]
    public class BookAssignment : ISoftDeletable, IAuditable
    {
        [Key]
        [Column("Id")]
        public long Id { get; set; }

        [Column("AssignmentStartDate")]
        public DateTime? AssignmentStartDate { get; set; }

        [Column("AssignmentEndDate")]
        public DateTime? AssignmentEndDate { get; set; }

        [Column("AssignmentExtendDate")]
        public DateTime? AssignmentExtendDate { get; set; }

        [Column("ApprovedBy")]
        public int? ApprovedBy { get; set; }

        [Column("Status")]
        public int? Status { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        [Column("CreatedBy")]
        public long? CreatedBy { get; set; }

        [Column("ModifiedBy")]
        public long? ModifiedBy { get; set; }

        [Column("UserId")]
        public int? UserId { get; set; }

        [Column("BookId")]
        public int? BookId { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [ForeignKey("BookId")]
        public virtual Book? Book { get; set; }
    }
}

