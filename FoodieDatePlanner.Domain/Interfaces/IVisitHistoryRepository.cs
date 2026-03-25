using FoodieDatePlanner.Domain.Entities;

namespace FoodieDatePlanner.Domain.Interfaces;

public interface IVisitHistoryRepository
{
    Task<IEnumerable<VisitHistory>> GetAllAsync();
    Task<VisitHistory?> GetByIdAsync(int id);
    Task<IEnumerable<VisitHistory>> GetByCoupleIdAsync(int coupleId);
    Task<IEnumerable<VisitHistory>> GetByRestaurantIdAsync(int restaurantId);
    Task<IEnumerable<VisitHistory>> GetRecentVisitsAsync(int coupleId, int count = 10);
    Task<VisitHistory> CreateAsync(VisitHistory visitHistory);
    Task<VisitHistory> UpdateAsync(VisitHistory visitHistory);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
