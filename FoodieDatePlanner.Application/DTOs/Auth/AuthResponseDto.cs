namespace FoodieDatePlanner.Application.DTOs.Auth;

/// <summary>
/// DTO cho response sau khi đăng nhập/đăng ký
/// </summary>
public class AuthResponseDto
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public CoupleDto? Couple { get; set; }
}

public class CoupleDto
{
    public int Id { get; set; }
    public int User1Id { get; set; }
    public int User2Id { get; set; }
    public string? CoupleName { get; set; }
}
