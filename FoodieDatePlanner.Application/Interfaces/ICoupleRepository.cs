using FoodieDatePlanner.Domain.Entities;

namespace FoodieDatePlanner.Application.Interfaces;

/// <summary>
/// Interface cho Couple Repository
/// </summary>
public interface ICoupleRepository : IRepository<Couple>
{
    Task<Couple?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<Couple?> GetByIdWithUsersAsync(int coupleId, CancellationToken cancellationToken = default);
    Task<bool> UserHasCoupleAsync(int userId, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
