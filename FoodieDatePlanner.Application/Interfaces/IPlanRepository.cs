using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Application.Interfaces;

public interface IPlanRepository : IRepository<Plan>
{
    Task<IEnumerable<Plan>> GetByCoupleIdAsync(int coupleId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Plan>> GetByDateRangeAsync(int coupleId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<Plan>> GetByStatusAsync(int coupleId, PlanStatus status, CancellationToken cancellationToken = default);
    Task<Plan?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);
}
