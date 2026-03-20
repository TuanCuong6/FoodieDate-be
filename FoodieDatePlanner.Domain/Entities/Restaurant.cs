using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Domain.Entities;

/// <summary>
/// Entity đại diện cho quán ăn
/// </summary>
public class Restaurant : BaseEntity
{
    public int CoupleId { get; set; }
    public int AreaId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Source { get; set; } // TikTok, Facebook, Instagram
    public string? SourceUrl { get; set; }
    public string? Notes { get; set; }
    public RestaurantStatus Status { get; set; } = RestaurantStatus.MuonAn;
    public int CreatedBy { get; set; }
    public DateTime? LastVisitDate { get; set; }
    
    // Navigation properties
    public virtual Couple Couple { get; set; } = null!;
    public virtual Area Area { get; set; } = null!;
    public virtual User Creator { get; set; } = null!;
    public virtual ICollection<Plan> Plans { get; set; } = new List<Plan>();
    public virtual ICollection<VisitHistory> VisitHistories { get; set; } = new List<VisitHistory>();
}
