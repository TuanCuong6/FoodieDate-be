namespace FoodieDatePlanner.Domain.Entities;

/// <summary>
/// Base entity với các thuộc tính chung
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
