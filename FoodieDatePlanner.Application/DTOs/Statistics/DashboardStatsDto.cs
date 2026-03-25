namespace FoodieDatePlanner.Application.DTOs.Statistics;

public class DashboardStatsDto
{
    public int TotalRestaurants { get; set; }
    public int TotalAreas { get; set; }
    public int TotalVisits { get; set; }
    public int UpcomingPlans { get; set; }
    public int WantToEatCount { get; set; }
    public int EatenCount { get; set; }
    public double? AverageRating { get; set; }
    public int TotalPlans { get; set; }
}
