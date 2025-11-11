namespace DataAccessLayer.Models.Base
{
    public abstract class AuditableEntity : IAuditable, ISoftDeletable
    {
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
