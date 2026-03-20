using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Domain.Entities;

/// <summary>
/// Entity đại diện cho lịch hẹn
/// </summary>
public class Plan : BaseEntity
{
    public int CoupleId { get; set; }
    public int RestaurantId { get; set; }
    public DateTime PlanDate { get; set; }
    public TimeSpan? PlanTime { get; set; }
    public PlanStatus Status { get; set; } = PlanStatus.SapDi;
    public string? Notes { get; set; }
    public int CreatedBy { get; set; }
    
    // Navigation properties
    public virtual Couple Couple { get; set; } = null!;
    public virtual Restaurant Restaurant { get; set; } = null!;
    public virtual User Creator { get; set; } = null!;
}
