using Microsoft.AspNetCore.Mvc;
using FoodieDatePlanner.Application.Interfaces;

namespace FoodieDatePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController : ControllerBase
{
    private readonly IStatisticsService _statisticsService;

    public StatisticsController(IStatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    /// <summary>
    /// Get dashboard statistics for a couple
    /// </summary>
    [HttpGet("dashboard/{coupleId}")]
    public async Task<IActionResult> GetDashboardStats(int coupleId)
    {
        var response = await _statisticsService.GetDashboardStatsAsync(coupleId);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    /// <summary>
    /// Get top visited restaurants
    /// </summary>
    [HttpGet("top-restaurants/{coupleId}")]
    public async Task<IActionResult> GetTopRestaurants(int coupleId, [FromQuery] int count = 10)
    {
        var response = await _statisticsService.GetTopRestaurantsAsync(coupleId, count);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    /// <summary>
    /// Get statistics by area
    /// </summary>
    [HttpGet("areas/{coupleId}")]
    public async Task<IActionResult> GetAreaStats(int coupleId)
    {
        var response = await _statisticsService.GetAreaStatsAsync(coupleId);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    /// <summary>
    /// Get monthly visit statistics
    /// </summary>
    [HttpGet("monthly-visits/{coupleId}")]
    public async Task<IActionResult> GetMonthlyVisitStats(int coupleId, [FromQuery] int months = 12)
    {
        var response = await _statisticsService.GetMonthlyVisitStatsAsync(coupleId, months);
        return response.Success ? Ok(response) : BadRequest(response);
    }
}
