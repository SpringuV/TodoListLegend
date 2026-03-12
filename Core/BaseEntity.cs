namespace Core
{
    public abstract class BaseEntity
    {
        public virtual int Id { get; protected set; }
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; protected set; } = DateTime.UtcNow;
    }
}
