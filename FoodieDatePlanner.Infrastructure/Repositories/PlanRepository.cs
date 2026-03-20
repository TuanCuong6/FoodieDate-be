using Microsoft.EntityFrameworkCore;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Enums;
using FoodieDatePlanner.Infrastructure.Data;

namespace FoodieDatePlanner.Infrastructure.Repositories;

public class PlanRepository : Repository<Plan>, IPlanRepository
{
    public PlanRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Plan>> GetByCoupleIdAsync(int coupleId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Restaurant)
            .Include(p => p.Creator)
            .Where(p => p.CoupleId == coupleId)
            .OrderByDescending(p => p.PlanDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Plan>> GetByDateRangeAsync(int coupleId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Restaurant)
            .Include(p => p.Creator)
            .Where(p => p.CoupleId == coupleId && p.PlanDate >= startDate && p.PlanDate <= endDate)
            .OrderBy(p => p.PlanDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Plan>> GetByStatusAsync(int coupleId, PlanStatus status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Restaurant)
            .Include(p => p.Creator)
            .Where(p => p.CoupleId == coupleId && p.Status == status)
            .OrderByDescending(p => p.PlanDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<Plan?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(p => p.Restaurant)
            .Include(p => p.Creator)
            .Include(p => p.Couple)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
}
