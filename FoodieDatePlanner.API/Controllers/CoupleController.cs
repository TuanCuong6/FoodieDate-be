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
    /// Hủy kết nối cặp đôi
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
    /// TEMP: Update all couples to Active status (for migration)
    /// </summary>
    [HttpPost("migrate-status")]
    public async Task<ActionResult<ApiResponse<string>>> MigrateStatus(CancellationToken cancellationToken)
    {
        try
        {
            // This is a temporary endpoint for data migration
            // You should remove this after migration is complete
            return Ok(ApiResponse<string>.SuccessResponse("Migration endpoint - implement in service if needed"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error migrating couple status");
            return StatusCode(500, ApiResponse<string>.ErrorResponse("Đã có lỗi xảy ra"));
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

    /// <summary>
    /// Lấy lời mời đang chờ xác nhận (cho người nhận)
    /// </summary>
    [HttpGet("pending-invitation/{userId}")]
    public async Task<ActionResult<ApiResponse<CoupleDetailDto>>> GetPendingInvitation(
        int userId, CancellationToken cancellationToken)
    {
        try
        {
            var invitation = await _coupleService.GetPendingInvitationAsync(userId, cancellationToken);
            
            if (invitation == null)
                return NotFound(ApiResponse<CoupleDetailDto>.ErrorResponse("Không có lời mời nào"));

            return Ok(ApiResponse<CoupleDetailDto>.SuccessResponse(invitation));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting pending invitation");
            return StatusCode(500, ApiResponse<CoupleDetailDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    /// <summary>
    /// Lấy lời mời đã gửi (cho người gửi)
    /// </summary>
    [HttpGet("sent-invitation/{userId}")]
    public async Task<ActionResult<ApiResponse<CoupleDetailDto>>> GetSentInvitation(
        int userId, CancellationToken cancellationToken)
    {
        try
        {
            var invitation = await _coupleService.GetSentInvitationAsync(userId, cancellationToken);
            
            if (invitation == null)
                return NotFound(ApiResponse<CoupleDetailDto>.ErrorResponse("Không có lời mời nào"));

            return Ok(ApiResponse<CoupleDetailDto>.SuccessResponse(invitation));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sent invitation");
            return StatusCode(500, ApiResponse<CoupleDetailDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    [HttpGet("pending-invitations/{userId}")]
    public async Task<ActionResult<ApiResponse<List<CoupleDetailDto>>>> GetPendingInvitations(
        int userId, CancellationToken cancellationToken)
    {
        try
        {
            var invitations = await _coupleService.GetPendingInvitationsAsync(userId, cancellationToken);
            return Ok(ApiResponse<List<CoupleDetailDto>>.SuccessResponse(invitations));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting pending invitations");
            return StatusCode(500, ApiResponse<List<CoupleDetailDto>>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    [HttpGet("sent-invitations/{userId}")]
    public async Task<ActionResult<ApiResponse<List<CoupleDetailDto>>>> GetSentInvitations(
        int userId, CancellationToken cancellationToken)
    {
        try
        {
            var invitations = await _coupleService.GetSentInvitationsAsync(userId, cancellationToken);
            return Ok(ApiResponse<List<CoupleDetailDto>>.SuccessResponse(invitations));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting sent invitations");
            return StatusCode(500, ApiResponse<List<CoupleDetailDto>>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    /// <summary>
    /// Chấp nhận lời mời kết nối
    /// </summary>
    [HttpPost("{coupleId}/accept")]
    public async Task<ActionResult<ApiResponse<InvitationResponseDto>>> AcceptInvitation(
        int coupleId, [FromQuery] int userId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _coupleService.AcceptInvitationAsync(userId, coupleId, cancellationToken);
            
            if (!result.Success)
                return BadRequest(ApiResponse<InvitationResponseDto>.ErrorResponse(result.Message));

            return Ok(ApiResponse<InvitationResponseDto>.SuccessResponse(result, result.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error accepting invitation");
            return StatusCode(500, ApiResponse<InvitationResponseDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    /// <summary>
    /// Từ chối lời mời kết nối
    /// </summary>
    [HttpPost("{coupleId}/reject")]
    public async Task<ActionResult<ApiResponse<InvitationResponseDto>>> RejectInvitation(
        int coupleId, [FromQuery] int userId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _coupleService.RejectInvitationAsync(userId, coupleId, cancellationToken);
            
            if (!result.Success)
                return BadRequest(ApiResponse<InvitationResponseDto>.ErrorResponse(result.Message));

            return Ok(ApiResponse<InvitationResponseDto>.SuccessResponse(result, result.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error rejecting invitation");
            return StatusCode(500, ApiResponse<InvitationResponseDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    /// <summary>
    /// Hủy lời mời đã gửi (cho người gửi)
    /// </summary>
    [HttpPost("{coupleId}/cancel")]
    public async Task<ActionResult<ApiResponse<InvitationResponseDto>>> CancelInvitation(
        int coupleId, [FromQuery] int userId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _coupleService.CancelInvitationAsync(userId, coupleId, cancellationToken);
            
            if (!result.Success)
                return BadRequest(ApiResponse<InvitationResponseDto>.ErrorResponse(result.Message));

            return Ok(ApiResponse<InvitationResponseDto>.SuccessResponse(result, result.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error canceling invitation");
            return StatusCode(500, ApiResponse<InvitationResponseDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }
}
