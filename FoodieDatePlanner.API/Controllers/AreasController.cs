using Microsoft.AspNetCore.Mvc;
using FoodieDatePlanner.Application.DTOs.Area;
using FoodieDatePlanner.Application.DTOs.Common;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Exceptions;

namespace FoodieDatePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AreasController : ControllerBase
{
    private readonly IAreaService _areaService;
    private readonly ILogger<AreasController> _logger;

    public AreasController(IAreaService areaService, ILogger<AreasController> logger)
    {
        _areaService = areaService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<AreaDto>>>> GetAreas(
        [FromQuery] int coupleId, CancellationToken cancellationToken)
    {
        try
        {
            var areas = await _areaService.GetAreasByCoupleAsync(coupleId, cancellationToken);
            return Ok(ApiResponse<IEnumerable<AreaDto>>.SuccessResponse(areas));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting areas for couple {CoupleId}", coupleId);
            return StatusCode(500, ApiResponse<IEnumerable<AreaDto>>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<AreaDto>>> GetArea(int id, CancellationToken cancellationToken)
    {
        try
        {
            var area = await _areaService.GetAreaByIdAsync(id, cancellationToken);
            return Ok(ApiResponse<AreaDto>.SuccessResponse(area));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<AreaDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting area {AreaId}", id);
            return StatusCode(500, ApiResponse<AreaDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<AreaDto>>> CreateArea(
        [FromBody] CreateAreaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var area = await _areaService.CreateAreaAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetArea), new { id = area.Id }, 
                ApiResponse<AreaDto>.SuccessResponse(area, "Tạo khu vực thành công"));
        }
        catch (ValidationException ex)
        {
            return Conflict(ApiResponse<AreaDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating area");
            return StatusCode(500, ApiResponse<AreaDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<AreaDto>>> UpdateArea(
        int id, [FromBody] UpdateAreaDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var area = await _areaService.UpdateAreaAsync(id, dto, cancellationToken);
            return Ok(ApiResponse<AreaDto>.SuccessResponse(area, "Cập nhật khu vực thành công"));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<AreaDto>.ErrorResponse(ex.Message));
        }
        catch (ValidationException ex)
        {
            return Conflict(ApiResponse<AreaDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating area {AreaId}", id);
            return StatusCode(500, ApiResponse<AreaDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteArea(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _areaService.DeleteAreaAsync(id, cancellationToken);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Xóa khu vực thành công"));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<object>.ErrorResponse(ex.Message));
        }
        catch (ValidationException ex)
        {
            return Conflict(ApiResponse<object>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting area {AreaId}", id);
            return StatusCode(500, ApiResponse<object>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }
}
