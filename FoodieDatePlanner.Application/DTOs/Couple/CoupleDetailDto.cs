using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Application.DTOs.Couple;

/// <summary>
/// DTO chi tiết của cặp đôi
/// </summary>
public class CoupleDetailDto
{
    public int Id { get; set; }
    public int User1Id { get; set; }
    public int User2Id { get; set; }
    public string? CoupleName { get; set; }
    public CoupleStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Thông tin user
    public UserInfoDto User1 { get; set; } = null!;
    public UserInfoDto User2 { get; set; } = null!;
}

public class UserInfoDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
