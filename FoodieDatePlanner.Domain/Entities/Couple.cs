using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Domain.Entities;

/// <summary>
/// Entity đại diện cho cặp đôi
/// </summary>
public class Couple : BaseEntity
{
    public int User1Id { get; set; }
    public int User2Id { get; set; }
    public string? CoupleName { get; set; }
    public CoupleStatus Status { get; set; } = CoupleStatus.Pending;
    
    // Navigation properties
    public virtual User User1 { get; set; } = null!;
    public virtual User User2 { get; set; } = null!;
    public virtual ICollection<Area> Areas { get; set; } = new List<Area>();
    public virtual ICollection<Restaurant> Restaurants { get; set; } = new List<Restaurant>();
    public virtual ICollection<Plan> Plans { get; set; } = new List<Plan>();
    public virtual ICollection<VisitHistory> VisitHistories { get; set; } = new List<VisitHistory>();
}
