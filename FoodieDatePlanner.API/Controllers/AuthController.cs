using Microsoft.AspNetCore.Mvc;
using FoodieDatePlanner.Application.DTOs.Auth;
using FoodieDatePlanner.Application.DTOs.Common;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Exceptions;

namespace FoodieDatePlanner.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(
        [FromBody] RegisterDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _authService.RegisterAsync(dto, cancellationToken);
            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Đăng ký thành công"));
        }
        catch (ValidationException ex)
        {
            return BadRequest(ApiResponse<AuthResponseDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration");
            return StatusCode(500, ApiResponse<AuthResponseDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(
        [FromBody] LoginDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _authService.LoginAsync(dto, cancellationToken);
            return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Đăng nhập thành công"));
        }
        catch (ValidationException ex)
        {
            return BadRequest(ApiResponse<AuthResponseDto>.ErrorResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login");
            return StatusCode(500, ApiResponse<AuthResponseDto>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }

    [HttpGet("check-email")]
    public async Task<ActionResult<ApiResponse<bool>>> CheckEmail(
        [FromQuery] string email, CancellationToken cancellationToken)
    {
        try
        {
            var exists = await _authService.EmailExistsAsync(email, cancellationToken);
            return Ok(ApiResponse<bool>.SuccessResponse(exists));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking email");
            return StatusCode(500, ApiResponse<bool>.ErrorResponse("Đã có lỗi xảy ra"));
        }
    }
}
