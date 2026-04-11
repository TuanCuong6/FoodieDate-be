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
    Task<bool> UserHasActiveCoupleAsync(int userId, CancellationToken cancellationToken = default);
    Task<Couple?> GetActiveByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<Couple?> GetLatestPendingReceivedInvitationAsync(int userId, CancellationToken cancellationToken = default);
    Task<Couple?> GetLatestSentInvitationAsync(int userId, CancellationToken cancellationToken = default);
    Task<List<Couple>> GetPendingReceivedInvitationsAsync(int userId, CancellationToken cancellationToken = default);
    Task<List<Couple>> GetSentInvitationsAsync(int userId, CancellationToken cancellationToken = default);
    Task<Couple?> GetPendingInvitationBetweenUsersAsync(int fromUserId, int toUserId, CancellationToken cancellationToken = default);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
