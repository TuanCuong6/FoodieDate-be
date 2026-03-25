namespace FoodieDatePlanner.Domain.Entities;

/// <summary>
/// Entity đại diện cho lịch sử đã đi ăn
/// </summary>
public class VisitHistory : BaseEntity
{
    public int CoupleId { get; set; }
    public int RestaurantId { get; set; }
    public DateTime VisitDate { get; set; }
    public int? Rating { get; set; } // 1-5 stars
    public string? Review { get; set; }
    public string? Notes { get; set; }
    public string? PhotoUrl { get; set; }
    
    // Navigation properties
    public virtual Couple Couple { get; set; } = null!;
    public virtual Restaurant Restaurant { get; set; } = null!;
}
