using Microsoft.EntityFrameworkCore;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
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
            .FirstOrDefaultAsync(c => c.User1Id == userId || c.User2Id == userId, cancellationToken);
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
            .AnyAsync(c => c.User1Id == userId || c.User2Id == userId, cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
