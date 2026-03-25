using Microsoft.EntityFrameworkCore;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Interfaces;
using FoodieDatePlanner.Infrastructure.Data;

namespace FoodieDatePlanner.Infrastructure.Repositories;

public class VisitHistoryRepository : IVisitHistoryRepository
{
    private readonly ApplicationDbContext _context;

    public VisitHistoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<VisitHistory>> GetAllAsync()
    {
        return await _context.VisitHistories
            .Include(v => v.Restaurant)
                .ThenInclude(r => r.Area)
            .Include(v => v.Couple)
            .OrderByDescending(v => v.VisitDate)
            .ToListAsync();
    }

    public async Task<VisitHistory?> GetByIdAsync(int id)
    {
        return await _context.VisitHistories
            .Include(v => v.Restaurant)
                .ThenInclude(r => r.Area)
            .Include(v => v.Couple)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    public async Task<IEnumerable<VisitHistory>> GetByCoupleIdAsync(int coupleId)
    {
        return await _context.VisitHistories
            .Include(v => v.Restaurant)
                .ThenInclude(r => r.Area)
            .Where(v => v.CoupleId == coupleId)
            .OrderByDescending(v => v.VisitDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<VisitHistory>> GetByRestaurantIdAsync(int restaurantId)
    {
        return await _context.VisitHistories
            .Include(v => v.Restaurant)
                .ThenInclude(r => r.Area)
            .Include(v => v.Couple)
            .Where(v => v.RestaurantId == restaurantId)
            .OrderByDescending(v => v.VisitDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<VisitHistory>> GetRecentVisitsAsync(int coupleId, int count = 10)
    {
        return await _context.VisitHistories
            .Include(v => v.Restaurant)
                .ThenInclude(r => r.Area)
            .Where(v => v.CoupleId == coupleId)
            .OrderByDescending(v => v.VisitDate)
            .Take(count)
            .ToListAsync();
    }

    public async Task<VisitHistory> CreateAsync(VisitHistory visitHistory)
    {
        visitHistory.CreatedAt = DateTime.UtcNow;
        _context.VisitHistories.Add(visitHistory);
        await _context.SaveChangesAsync();
        
        // Reload with includes
        return (await GetByIdAsync(visitHistory.Id))!;
    }

    public async Task<VisitHistory> UpdateAsync(VisitHistory visitHistory)
    {
        visitHistory.UpdatedAt = DateTime.UtcNow;
        _context.VisitHistories.Update(visitHistory);
        await _context.SaveChangesAsync();
        
        // Reload with includes
        return (await GetByIdAsync(visitHistory.Id))!;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var visitHistory = await _context.VisitHistories.FindAsync(id);
        if (visitHistory == null)
            return false;

        _context.VisitHistories.Remove(visitHistory);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.VisitHistories.AnyAsync(v => v.Id == id);
    }
}
