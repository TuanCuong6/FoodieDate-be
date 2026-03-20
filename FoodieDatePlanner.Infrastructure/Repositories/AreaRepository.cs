using Microsoft.EntityFrameworkCore;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Infrastructure.Data;

namespace FoodieDatePlanner.Infrastructure.Repositories;

public class AreaRepository : Repository<Area>, IAreaRepository
{
    public AreaRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Area>> GetByCoupleIdAsync(int coupleId, 
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(a => a.CoupleId == coupleId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Area?> GetByNameAndCoupleAsync(string name, int coupleId, 
        CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .FirstOrDefaultAsync(a => a.Name == name && a.CoupleId == coupleId, 
                cancellationToken);
    }
}
