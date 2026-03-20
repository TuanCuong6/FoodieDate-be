using Microsoft.AspNetCore.Mvc;
using FoodieDatePlanner.Application.DTOs.User;
using FoodieDatePlanner.Application.DTOs.Common;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Exceptions;

namespace FoodieDatePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UserController> _logger;

    public UserController(IUserService userService, ILogger<UserController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Lấy thông tin profile người dùng
    /// </summary>
    [HttpGet("{userId}")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> GetProfile(
        int userId, CancellationToken cancellationToken)
    {
        try
        {
            var profile = await _userService.GetProfileAsync(userId, cancellationToken);
            return Ok(ApiResponse<UserProfileDto>.SuccessResponse(profile));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<UserProfileDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting profile for user {UserId}", userId);
            return StatusCode(500, ApiResponse<UserProfileDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    /// <summary>
    /// UC04: Cập nhật profile người dùng
    /// </summary>
    [HttpPut("{userId}")]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> UpdateProfile(
        int userId, [FromBody] UpdateProfileDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var profile = await _userService.UpdateProfileAsync(userId, dto, cancellationToken);
            return Ok(ApiResponse<UserProfileDto>.SuccessResponse(profile, "Cập nhật profile thành công"));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<UserProfileDto>.ErrorResponse(ex.Message));
        }
        catch (ValidationException ex)
        {
            return BadRequest(ApiResponse<UserProfileDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating profile for user {UserId}", userId);
            return StatusCode(500, ApiResponse<UserProfileDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }
}
