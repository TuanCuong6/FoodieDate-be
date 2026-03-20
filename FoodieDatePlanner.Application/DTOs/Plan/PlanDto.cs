using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Application.DTOs.Plan;

public class PlanDto
{
    public int Id { get; set; }
    public int CoupleId { get; set; }
    public int RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string? RestaurantAddress { get; set; }
    public DateTime PlanDate { get; set; }
    public TimeSpan? PlanTime { get; set; }
    public PlanStatus Status { get; set; }
    public string? Notes { get; set; }
    public int CreatedBy { get; set; }
    public string CreatedByName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
