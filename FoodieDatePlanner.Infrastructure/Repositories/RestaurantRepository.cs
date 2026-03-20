using Microsoft.EntityFrameworkCore;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Enums;
using FoodieDatePlanner.Infrastructure.Data;

namespace FoodieDatePlanner.Infrastructure.Repositories;

public class RestaurantRepository : Repository<Restaurant>, IRestaurantRepository
{
    public RestaurantRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Restaurant>> GetByCoupleIdAsync(int coupleId, 
        int? areaId = null, RestaurantStatus? status = null, 
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(r => r.CoupleId == coupleId);

        if (areaId.HasValue)
            query = query.Where(r => r.AreaId == areaId.Value);

        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Restaurant>> GetWithAreaInfoAsync(int coupleId, 
        int? areaId = null, RestaurantStatus? status = null, 
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(r => r.Area)
            .Where(r => r.CoupleId == coupleId);

        if (areaId.HasValue)
            query = query.Where(r => r.AreaId == areaId.Value);

        if (status.HasValue)
            query = query.Where(r => r.Status == status.Value);

        return await query
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
