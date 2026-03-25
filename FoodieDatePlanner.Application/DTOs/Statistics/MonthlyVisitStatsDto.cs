namespace FoodieDatePlanner.Application.DTOs.Statistics;

public class MonthlyVisitStatsDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public int VisitCount { get; set; }
}
