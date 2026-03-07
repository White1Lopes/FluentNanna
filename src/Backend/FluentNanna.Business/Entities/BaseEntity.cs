namespace FluentNanna.Business.Entities;

public abstract class BaseEntity
{
    public string Id { get; set; } = Guid.CreateVersion7().ToString();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}