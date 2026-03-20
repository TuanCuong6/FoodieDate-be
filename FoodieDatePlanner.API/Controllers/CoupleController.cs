using Microsoft.AspNetCore.Mvc;
using FoodieDatePlanner.Application.DTOs.Couple;
using FoodieDatePlanner.Application.DTOs.Common;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Exceptions;

namespace FoodieDatePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoupleController : ControllerBase
{
    private readonly ICoupleService _coupleService;
    private readonly ILogger<CoupleController> _logger;

    public CoupleController(ICoupleService coupleService, ILogger<CoupleController> logger)
    {
        _coupleService = coupleService;
        _logger = logger;
    }

    /// <summary>
    /// UC03: Tạo cặp đôi mới
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<CoupleDetailDto>>> CreateCouple(
        [FromBody] CreateCoupleDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var couple = await _coupleService.CreateCoupleAsync(dto, cancellationToken);
            return Ok(ApiResponse<CoupleDetailDto>.SuccessResponse(couple, "Tạo cặp đôi thành công"));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<CoupleDetailDto>.ErrorResponse(ex.Message));
        }
        catch (ValidationException ex)
        {
            return BadRequest(ApiResponse<CoupleDetailDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating couple");
            return StatusCode(500, ApiResponse<CoupleDetailDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    /// <summary>
    /// Lấy thông tin cặp đôi của user
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<ApiResponse<CoupleDetailDto>>> GetCoupleByUserId(
        int userId, CancellationToken cancellationToken)
    {
        try
        {
            var couple = await _coupleService.GetCoupleByUserIdAsync(userId, cancellationToken);
            return Ok(ApiResponse<CoupleDetailDto>.SuccessResponse(couple));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<CoupleDetailDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting couple for user {UserId}", userId);
            return StatusCode(500, ApiResponse<CoupleDetailDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    /// <summary>
    /// UC04: Cập nhật thông tin cặp đôi
    /// </summary>
    [HttpPut("{coupleId}")]
    public async Task<ActionResult<ApiResponse<CoupleDetailDto>>> UpdateCouple(
        int coupleId, [FromBody] UpdateCoupleDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var couple = await _coupleService.UpdateCoupleAsync(coupleId, dto, cancellationToken);
            return Ok(ApiResponse<CoupleDetailDto>.SuccessResponse(couple, "Cập nhật cặp đôi thành công"));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<CoupleDetailDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating couple {CoupleId}", coupleId);
            return StatusCode(500, ApiResponse<CoupleDetailDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    /// <summary>
    /// UC06: Hủy kết nối cặp đôi
    /// </summary>
    [HttpDelete("{coupleId}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteCouple(
        int coupleId, CancellationToken cancellationToken)
    {
        try
        {
            await _coupleService.DeleteCoupleAsync(coupleId, cancellationToken);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Hủy kết nối thành công"));
        }
        catch (NotFoundException ex)
        {
            return NotFound(ApiResponse<object>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting couple {CoupleId}", coupleId);
            return StatusCode(500, ApiResponse<object>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    /// <summary>
    /// UC05: Gửi lời mời kết nối
    /// </summary>
    [HttpPost("invite")]
    public async Task<ActionResult<ApiResponse<InvitationResponseDto>>> SendInvitation(
        [FromQuery] int userId, [FromBody] InvitationDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _coupleService.SendInvitationAsync(userId, dto, cancellationToken);
            
            if (!result.Success)
                return BadRequest(ApiResponse<InvitationResponseDto>.ErrorResponse(result.Message));

            return Ok(ApiResponse<InvitationResponseDto>.SuccessResponse(result, result.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending invitation");
            return StatusCode(500, ApiResponse<InvitationResponseDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }
}
