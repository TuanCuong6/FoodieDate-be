using FoodieDatePlanner.Domain.Interfaces;

namespace FoodieDatePlanner.Application.Interfaces;

/// <summary>
/// Unit of Work pattern - quản lý transactions
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IAreaRepository Areas { get; }
    IRestaurantRepository Restaurants { get; }
    Domain.Interfaces.IPlanRepository Plans { get; }
    IUserRepository Users { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
