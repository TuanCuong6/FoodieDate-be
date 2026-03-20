namespace FoodieDatePlanner.Application.DTOs.Auth;

/// <summary>
/// DTO cho đăng nhập
/// </summary>
public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
