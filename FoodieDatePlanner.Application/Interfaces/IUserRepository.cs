using FoodieDatePlanner.Domain.Entities;

namespace FoodieDatePlanner.Application.Interfaces;

/// <summary>
/// Repository interface cho User
/// </summary>
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<Couple?> GetCoupleByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
