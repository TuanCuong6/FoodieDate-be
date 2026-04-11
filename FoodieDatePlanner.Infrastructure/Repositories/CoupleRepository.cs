using Microsoft.EntityFrameworkCore;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Enums;
using FoodieDatePlanner.Infrastructure.Data;

namespace FoodieDatePlanner.Infrastructure.Repositories;

/// <summary>
/// Repository cho Couple entity
/// </summary>
public class CoupleRepository : Repository<Couple>, ICoupleRepository
{
    public CoupleRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Couple?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.User1)
            .Include(c => c.User2)
            .Where(c => c.User1Id == userId || c.User2Id == userId)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> UserHasActiveCoupleAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(c => (c.User1Id == userId || c.User2Id == userId) && c.Status == CoupleStatus.Active, cancellationToken);
    }

    public async Task<Couple?> GetActiveByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.User1)
            .Include(c => c.User2)
            .Where(c => (c.User1Id == userId || c.User2Id == userId) && c.Status == CoupleStatus.Active)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Couple?> GetLatestPendingReceivedInvitationAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.User1)
            .Include(c => c.User2)
            .Where(c => c.User2Id == userId && c.Status == CoupleStatus.Pending)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Couple?> GetLatestSentInvitationAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.User1)
            .Include(c => c.User2)
            .Where(c => c.User1Id == userId && (c.Status == CoupleStatus.Pending || c.Status == CoupleStatus.Rejected))
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<Couple>> GetPendingReceivedInvitationsAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.User1)
            .Include(c => c.User2)
            .Where(c => c.User2Id == userId && c.Status == CoupleStatus.Pending)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Couple>> GetSentInvitationsAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.User1)
            .Include(c => c.User2)
            .Where(c => c.User1Id == userId && (c.Status == CoupleStatus.Pending || c.Status == CoupleStatus.Rejected))
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Couple?> GetPendingInvitationBetweenUsersAsync(int fromUserId, int toUserId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(c => c.User1Id == fromUserId && c.User2Id == toUserId && c.Status == CoupleStatus.Pending)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Couple?> GetByIdWithUsersAsync(int coupleId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(c => c.User1)
            .Include(c => c.User2)
            .FirstOrDefaultAsync(c => c.Id == coupleId, cancellationToken);
    }

    public async Task<bool> UserHasCoupleAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .AnyAsync(c => (c.User1Id == userId || c.User2Id == userId) && c.Status != CoupleStatus.Rejected, cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
