namespace FoodieDatePlanner.Application.DTOs.Statistics;

public class RestaurantStatsDto
{
    public int RestaurantId { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string AreaName { get; set; } = string.Empty;
    public int VisitCount { get; set; }
    public double? AverageRating { get; set; }
    public DateTime? LastVisitDate { get; set; }
}
