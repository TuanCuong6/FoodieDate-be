namespace FoodieDatePlanner.Application.DTOs.VisitHistory;

public class VisitHistoryDto
{
    public int Id { get; set; }
    public int CoupleId { get; set; }
    public int RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string? RestaurantAddress { get; set; }
    public string AreaName { get; set; } = string.Empty;
    public DateTime VisitDate { get; set; }
    public int? Rating { get; set; } // 1-5 stars
    public string? Review { get; set; }
    public string? Notes { get; set; }
    public string? PhotoUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
