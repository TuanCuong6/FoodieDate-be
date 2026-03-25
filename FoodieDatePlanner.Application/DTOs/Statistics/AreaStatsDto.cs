namespace FoodieDatePlanner.Application.DTOs.Statistics;

public class AreaStatsDto
{
    public int AreaId { get; set; }
    public string AreaName { get; set; } = string.Empty;
    public int RestaurantCount { get; set; }
    public int VisitCount { get; set; }
}
