using DataAccessLayer.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models
{
    [Table("Users")]
    public class User : ISoftDeletable, IAuditable
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("Serial_No"), MaxLength(22)]
        public string? SerialNo { get; set; }

        [Column("User_Email"), MaxLength(256)]
        public string? UserEmail { get; set; }

        [Column("Password"), MaxLength(250)]
        public string? Password { get; set; }

        [Column("Start_Date", TypeName = "date")]
        public DateTime? StartDate { get; set; }

        [Column("End_Date", TypeName = "date")]
        public DateTime? EndDate { get; set; }

        [Column("Role_ID")]
        public int? RoleId { get; set; }

        [Column("Last_Modified", TypeName = "date")]
        public DateTime? LastModified { get; set; }

        [Column("Status_ID")]
        public int? StatusId { get; set; }

        [Column("Subscription_ID")]
        public int? SubscriptionId { get; set; }

        [Column("ProfileKey"), MaxLength(20)]
        public string? ProfileKey { get; set; }

        [Column("IsActive")]
        public bool IsActive { get; set; } = true;

        [Column("IsSignup")]
        public bool IsSignup { get; set; } = false;

        public bool IsDeleted { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        // Navigation properties
        public virtual ICollection<Profile> Profiles { get; set; } = new List<Profile>();
        public virtual ICollection<BookAssignment> BookAssignments { get; set; } = new List<BookAssignment>();
        public virtual ICollection<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
    }
}
