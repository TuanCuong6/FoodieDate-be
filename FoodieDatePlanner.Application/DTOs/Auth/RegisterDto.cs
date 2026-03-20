namespace FoodieDatePlanner.Application.DTOs.Auth;

/// <summary>
/// DTO cho đăng ký user mới
/// </summary>
public class RegisterDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
