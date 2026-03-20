using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Application.DTOs.Plan;

public class UpdatePlanDto
{
    public DateTime? PlanDate { get; set; }
    public TimeSpan? PlanTime { get; set; }
    public PlanStatus? Status { get; set; }
    public string? Notes { get; set; }
}
