using Microsoft.AspNetCore.Mvc;
using FoodieDatePlanner.Application.DTOs.VisitHistory;
using FoodieDatePlanner.Application.Interfaces;

namespace FoodieDatePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisitHistoriesController : ControllerBase
{
    private readonly IVisitHistoryService _visitHistoryService;

    public VisitHistoriesController(IVisitHistoryService visitHistoryService)
    {
        _visitHistoryService = visitHistoryService;
    }

    /// <summary>
    /// Get all visit histories
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await _visitHistoryService.GetAllAsync();
        return response.Success ? Ok(response) : BadRequest(response);
    }

    /// <summary>
    /// Get visit history by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var response = await _visitHistoryService.GetByIdAsync(id);
        return response.Success ? Ok(response) : NotFound(response);
    }

    /// <summary>
    /// Get visit histories by couple ID
    /// </summary>
    [HttpGet("couple/{coupleId}")]
    public async Task<IActionResult> GetByCoupleId(int coupleId)
    {
        var response = await _visitHistoryService.GetByCoupleIdAsync(coupleId);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    /// <summary>
    /// Get visit histories by restaurant ID
    /// </summary>
    [HttpGet("restaurant/{restaurantId}")]
    public async Task<IActionResult> GetByRestaurantId(int restaurantId)
    {
        var response = await _visitHistoryService.GetByRestaurantIdAsync(restaurantId);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    /// <summary>
    /// Get recent visits for a couple
    /// </summary>
    [HttpGet("couple/{coupleId}/recent")]
    public async Task<IActionResult> GetRecentVisits(int coupleId, [FromQuery] int count = 10)
    {
        var response = await _visitHistoryService.GetRecentVisitsAsync(coupleId, count);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    /// <summary>
    /// Create a new visit history
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVisitHistoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _visitHistoryService.CreateAsync(dto);
        return response.Success 
            ? CreatedAtAction(nameof(GetById), new { id = response.Data!.Id }, response)
            : BadRequest(response);
    }

    /// <summary>
    /// Update a visit history
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateVisitHistoryDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _visitHistoryService.UpdateAsync(id, dto);
        return response.Success ? Ok(response) : BadRequest(response);
    }

    /// <summary>
    /// Delete a visit history
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _visitHistoryService.DeleteAsync(id);
        return response.Success ? Ok(response) : NotFound(response);
    }
}
