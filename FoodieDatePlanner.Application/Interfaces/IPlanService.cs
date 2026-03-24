using FoodieDatePlanner.Application.DTOs.Plan;

namespace FoodieDatePlanner.Application.Interfaces
{
    public interface IPlanService
    {
        Task<PlanDto?> GetPlanByIdAsync(int id);
        Task<IEnumerable<PlanDto>> GetPlansByCoupleIdAsync(int coupleId, string? status = null);
        Task<IEnumerable<PlanDto>> GetUpcomingPlansAsync(int coupleId);
        Task<IEnumerable<PlanDto>> GetPlansByDateRangeAsync(int coupleId, DateTime startDate, DateTime endDate);
        Task<PlanDto> CreatePlanAsync(CreatePlanDto dto);
        Task<PlanDto?> UpdatePlanAsync(int id, UpdatePlanDto dto);
        Task<bool> DeletePlanAsync(int id);
        Task<PlanDto?> MarkAsCompletedAsync(int id);
        Task<PlanDto?> MarkAsCancelledAsync(int id);
        Task<int?> RandomRestaurantAsync(int coupleId);
    }
}
