using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Domain.Interfaces
{
    public interface IPlanRepository
    {
        Task<Plan?> GetByIdAsync(int id);
        Task<IEnumerable<Plan>> GetByCoupleIdAsync(int coupleId);
        Task<IEnumerable<Plan>> GetByStatusAsync(int coupleId, PlanStatus status);
        Task<IEnumerable<Plan>> GetByDateRangeAsync(int coupleId, DateTime startDate, DateTime endDate);
        Task<IEnumerable<Plan>> GetUpcomingPlansAsync(int coupleId);
        Task<Plan> AddAsync(Plan plan);
        Task<Plan> UpdateAsync(Plan plan);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
