using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Interfaces;
using FoodieDatePlanner.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FoodieDatePlanner.Infrastructure.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly ApplicationDbContext _context;

        public PlanRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Plan?> GetByIdAsync(int id)
        {
            return await _context.Plans
                .Include(p => p.Restaurant)
                    .ThenInclude(r => r.Area)
                .Include(p => p.Couple)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Plan>> GetByCoupleIdAsync(int coupleId)
        {
            return await _context.Plans
                .Include(p => p.Restaurant)
                    .ThenInclude(r => r.Area)
                .Where(p => p.CoupleId == coupleId)
                .OrderByDescending(p => p.PlanDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Plan>> GetByStatusAsync(int coupleId, Domain.Enums.PlanStatus status)
        {
            return await _context.Plans
                .Include(p => p.Restaurant)
                    .ThenInclude(r => r.Area)
                .Where(p => p.CoupleId == coupleId && p.Status == status)
                .OrderByDescending(p => p.PlanDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Plan>> GetByDateRangeAsync(int coupleId, DateTime startDate, DateTime endDate)
        {
            return await _context.Plans
                .Include(p => p.Restaurant)
                    .ThenInclude(r => r.Area)
                .Where(p => p.CoupleId == coupleId 
                    && p.PlanDate >= startDate 
                    && p.PlanDate <= endDate)
                .OrderBy(p => p.PlanDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Plan>> GetUpcomingPlansAsync(int coupleId)
        {
            var today = DateTime.Today;
            return await _context.Plans
                .Include(p => p.Restaurant)
                    .ThenInclude(r => r.Area)
                .Where(p => p.CoupleId == coupleId 
                    && p.Status == Domain.Enums.PlanStatus.SapDi
                    && p.PlanDate >= today)
                .OrderBy(p => p.PlanDate)
                .ToListAsync();
        }

        public async Task<Plan> AddAsync(Plan plan)
        {
            await _context.Plans.AddAsync(plan);
            await _context.SaveChangesAsync();
            
            // Reload with includes
            return await GetByIdAsync(plan.Id) ?? plan;
        }

        public async Task<Plan> UpdateAsync(Plan plan)
        {
            plan.UpdatedAt = DateTime.UtcNow;
            _context.Plans.Update(plan);
            await _context.SaveChangesAsync();
            
            // Reload with includes
            return await GetByIdAsync(plan.Id) ?? plan;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var plan = await _context.Plans.FindAsync(id);
            if (plan == null)
                return false;

            _context.Plans.Remove(plan);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Plans.AnyAsync(p => p.Id == id);
        }
    }
}
