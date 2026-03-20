namespace FoodieDatePlanner.Domain.Entities;

/// <summary>
/// Entity đại diện cho khu vực
/// </summary>
public class Area : BaseEntity
{
    public int CoupleId { get; set; }
    public string Name { get; set; } = string.Empty;
    
    // Navigation properties
    public virtual Couple Couple { get; set; } = null!;
    public virtual ICollection<Restaurant> Restaurants { get; set; } = new List<Restaurant>();
}
