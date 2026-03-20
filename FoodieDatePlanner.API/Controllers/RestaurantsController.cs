using Microsoft.AspNetCore.Mvc;
using FoodieDatePlanner.Application.DTOs.Restaurant;
using FoodieDatePlanner.Application.DTOs.Common;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Enums;
using FoodieDatePlanner.Domain.Exceptions;

namespace FoodieDatePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _restaurantService;
    private readonly ILogger<RestaurantsController> _logger;

    public RestaurantsController(IRestaurantService restaurantService, 
        ILogger<RestaurantsController> logger)
    {
        _restaurantService = restaurantService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IEnumerable<RestaurantDto>>>> GetRestaurants(
        [FromQuery] int coupleId,
        [FromQuery] int? areaId,
        [FromQuery] RestaurantStatus? status,
        CancellationToken cancellationToken)
    {
        try
        {
            var restaurants = await _restaurantService.GetRestaurantsAsync(
                coupleId, areaId, status, cancellationToken);
            return Ok(ApiResponse<IEnumerable<RestaurantDto>>.SuccessResponse(restaurants));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting restaurants");
            return StatusCode(500, ApiResponse<IEnumerable<RestaurantDto>>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<RestaurantDto>>> GetRestaurant(
        int id, CancellationToken cancellationToken)
    {
        try
        {
            var restaurant = await _restaurantService.GetRestaurantByIdAsync(id, cancellationToken);
            return Ok(ApiResponse<RestaurantDto>.SuccessResponse(restaurant));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<RestaurantDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting restaurant {RestaurantId}", id);
            return StatusCode(500, ApiResponse<RestaurantDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<RestaurantDto>>> CreateRestaurant(
        [FromBody] CreateRestaurantDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var restaurant = await _restaurantService.CreateRestaurantAsync(dto, cancellationToken);
            return CreatedAtAction(nameof(GetRestaurant), new { id = restaurant.Id },
                ApiResponse<RestaurantDto>.SuccessResponse(restaurant, "Tạo quán ăn thành công"));
        }
        catch (ValidationException ex)
        {
            return BadRequest(ApiResponse<RestaurantDto>.ErrorResponse(ex.Message));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<RestaurantDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating restaurant");
            return StatusCode(500, ApiResponse<RestaurantDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<RestaurantDto>>> UpdateRestaurant(
        int id, [FromBody] UpdateRestaurantDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var restaurant = await _restaurantService.UpdateRestaurantAsync(id, dto, cancellationToken);
            return Ok(ApiResponse<RestaurantDto>.SuccessResponse(restaurant, "Cập nhật quán ăn thành công"));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<RestaurantDto>.ErrorResponse(ex.Message));
        }
        catch (ValidationException ex)
        {
            return BadRequest(ApiResponse<RestaurantDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating restaurant {RestaurantId}", id);
            return StatusCode(500, ApiResponse<RestaurantDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteRestaurant(
        int id, CancellationToken cancellationToken)
    {
        try
        {
            await _restaurantService.DeleteRestaurantAsync(id, cancellationToken);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Xóa quán ăn thành công"));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<object>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting restaurant {RestaurantId}", id);
            return StatusCode(500, ApiResponse<object>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }
}
