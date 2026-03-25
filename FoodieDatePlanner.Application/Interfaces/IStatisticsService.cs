using FoodieDatePlanner.Application.DTOs.Common;
using FoodieDatePlanner.Application.DTOs.Statistics;

namespace FoodieDatePlanner.Application.Interfaces;

public interface IStatisticsService
{
    Task<ApiResponse<DashboardStatsDto>> GetDashboardStatsAsync(int coupleId);
    Task<ApiResponse<IEnumerable<RestaurantStatsDto>>> GetTopRestaurantsAsync(int coupleId, int count = 10);
    Task<ApiResponse<IEnumerable<AreaStatsDto>>> GetAreaStatsAsync(int coupleId);
    Task<ApiResponse<IEnumerable<MonthlyVisitStatsDto>>> GetMonthlyVisitStatsAsync(int coupleId, int months = 12);
}
