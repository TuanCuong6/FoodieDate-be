namespace FoodieDatePlanner.Application.DTOs.Plan;

public class CreatePlanDto
{
    public int RestaurantId { get; set; }
    public DateTime PlanDate { get; set; }
    public TimeSpan? PlanTime { get; set; }
    public string? Notes { get; set; }
}
