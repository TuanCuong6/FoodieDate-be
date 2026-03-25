using FoodieDatePlanner.Application.DTOs.Common;
using FoodieDatePlanner.Application.DTOs.Statistics;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Enums;
using FoodieDatePlanner.Domain.Interfaces;

namespace FoodieDatePlanner.Application.Services;

public class StatisticsService : IStatisticsService
{
    private readonly IRestaurantRepository _restaurantRepository;
    private readonly IAreaRepository _areaRepository;
    private readonly IVisitHistoryRepository _visitHistoryRepository;
    private readonly Domain.Interfaces.IPlanRepository _planRepository;
    private readonly ICoupleRepository _coupleRepository;

    public StatisticsService(
        IRestaurantRepository restaurantRepository,
        IAreaRepository areaRepository,
        IVisitHistoryRepository visitHistoryRepository,
        Domain.Interfaces.IPlanRepository planRepository,
        ICoupleRepository coupleRepository)
    {
        _restaurantRepository = restaurantRepository;
        _areaRepository = areaRepository;
        _visitHistoryRepository = visitHistoryRepository;
        _planRepository = planRepository;
        _coupleRepository = coupleRepository;
    }

    public async Task<ApiResponse<DashboardStatsDto>> GetDashboardStatsAsync(int coupleId)
    {
        // Validate couple exists
        if (!await _coupleRepository.ExistsAsync(c => c.Id == coupleId))
            return ApiResponse<DashboardStatsDto>.ErrorResponse("Couple not found");

        var restaurants = await _restaurantRepository.GetByCoupleIdAsync(coupleId);
        var visits = await _visitHistoryRepository.GetByCoupleIdAsync(coupleId);
        var plans = await _planRepository.GetByCoupleIdAsync(coupleId);
        var areas = await _areaRepository.GetByCoupleIdAsync(coupleId);

        var stats = new DashboardStatsDto
        {
            TotalRestaurants = restaurants.Count(),
            TotalAreas = areas.Count(),
            TotalVisits = visits.Count(),
            UpcomingPlans = plans.Count(p => p.Status == PlanStatus.SapDi),
            WantToEatCount = restaurants.Count(r => r.Status == RestaurantStatus.MuonAn),
            EatenCount = restaurants.Count(r => r.Status == RestaurantStatus.DaAn),
            AverageRating = visits.Any(v => v.Rating.HasValue) 
                ? visits.Where(v => v.Rating.HasValue).Average(v => v.Rating!.Value) 
                : null,
            TotalPlans = plans.Count()
        };

        return ApiResponse<DashboardStatsDto>.SuccessResponse(stats);
    }

    public async Task<ApiResponse<IEnumerable<RestaurantStatsDto>>> GetTopRestaurantsAsync(int coupleId, int count = 10)
    {
        // Validate couple exists
        if (!await _coupleRepository.ExistsAsync(c => c.Id == coupleId))
            return ApiResponse<IEnumerable<RestaurantStatsDto>>.ErrorResponse("Couple not found");

        if (count <= 0 || count > 100)
            return ApiResponse<IEnumerable<RestaurantStatsDto>>.ErrorResponse("Count must be between 1 and 100");

        var visits = await _visitHistoryRepository.GetByCoupleIdAsync(coupleId);
        
        var restaurantStats = visits
            .GroupBy(v => new { v.RestaurantId, RestaurantName = v.Restaurant.Name, AreaName = v.Restaurant.Area.Name })
            .Select(g => new RestaurantStatsDto
            {
                RestaurantId = g.Key.RestaurantId,
                RestaurantName = g.Key.RestaurantName,
                AreaName = g.Key.AreaName,
                VisitCount = g.Count(),
                AverageRating = g.Any(v => v.Rating.HasValue) 
                    ? g.Where(v => v.Rating.HasValue).Average(v => v.Rating!.Value) 
                    : null,
                LastVisitDate = g.Max(v => v.VisitDate)
            })
            .OrderByDescending(s => s.VisitCount)
            .ThenByDescending(s => s.AverageRating)
            .Take(count)
            .ToList();

        return ApiResponse<IEnumerable<RestaurantStatsDto>>.SuccessResponse(restaurantStats);
    }

    public async Task<ApiResponse<IEnumerable<AreaStatsDto>>> GetAreaStatsAsync(int coupleId)
    {
        // Validate couple exists
        if (!await _coupleRepository.ExistsAsync(c => c.Id == coupleId))
            return ApiResponse<IEnumerable<AreaStatsDto>>.ErrorResponse("Couple not found");

        var restaurants = await _restaurantRepository.GetByCoupleIdAsync(coupleId);
        var visits = await _visitHistoryRepository.GetByCoupleIdAsync(coupleId);

        var areaStats = restaurants
            .GroupBy(r => new { r.AreaId, r.Area.Name })
            .Select(g => new AreaStatsDto
            {
                AreaId = g.Key.AreaId,
                AreaName = g.Key.Name,
                RestaurantCount = g.Count(),
                VisitCount = visits.Count(v => g.Any(r => r.Id == v.RestaurantId))
            })
            .OrderByDescending(s => s.VisitCount)
            .ThenByDescending(s => s.RestaurantCount)
            .ToList();

        return ApiResponse<IEnumerable<AreaStatsDto>>.SuccessResponse(areaStats);
    }

    public async Task<ApiResponse<IEnumerable<MonthlyVisitStatsDto>>> GetMonthlyVisitStatsAsync(int coupleId, int months = 12)
    {
        // Validate couple exists
        if (!await _coupleRepository.ExistsAsync(c => c.Id == coupleId))
            return ApiResponse<IEnumerable<MonthlyVisitStatsDto>>.ErrorResponse("Couple not found");

        if (months <= 0 || months > 24)
            return ApiResponse<IEnumerable<MonthlyVisitStatsDto>>.ErrorResponse("Months must be between 1 and 24");

        var visits = await _visitHistoryRepository.GetByCoupleIdAsync(coupleId);
        var startDate = DateTime.UtcNow.AddMonths(-months);

        var monthlyStats = visits
            .Where(v => v.VisitDate >= startDate)
            .GroupBy(v => new { v.VisitDate.Year, v.VisitDate.Month })
            .Select(g => new MonthlyVisitStatsDto
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                MonthName = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                VisitCount = g.Count()
            })
            .OrderBy(s => s.Year)
            .ThenBy(s => s.Month)
            .ToList();

        return ApiResponse<IEnumerable<MonthlyVisitStatsDto>>.SuccessResponse(monthlyStats);
    }
}
