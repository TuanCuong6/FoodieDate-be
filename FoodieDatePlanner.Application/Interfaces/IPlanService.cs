using FoodieDatePlanner.Application.DTOs.Plan;
using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Application.Interfaces;

public interface IPlanService
{
    Task<IEnumerable<PlanDto>> GetPlansByCoupleAsync(int coupleId, CancellationToken cancellationToken = default);
    Task<IEnumerable<PlanDto>> GetPlansByDateRangeAsync(int coupleId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<PlanDto> GetPlanByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PlanDto> CreatePlanAsync(int coupleId, int userId, CreatePlanDto dto, CancellationToken cancellationToken = default);
    Task<PlanDto> UpdatePlanAsync(int id, UpdatePlanDto dto, CancellationToken cancellationToken = default);
    Task DeletePlanAsync(int id, CancellationToken cancellationToken = default);
    Task<PlanDto> MarkAsCompletedAsync(int id, CancellationToken cancellationToken = default);
}
