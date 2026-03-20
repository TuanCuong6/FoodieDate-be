namespace FoodieDatePlanner.Application.DTOs.Couple;

/// <summary>
/// DTO để gửi lời mời kết nối
/// </summary>
public class InvitationDto
{
    public string PartnerEmail { get; set; } = string.Empty;
    public string? CoupleName { get; set; }
}

/// <summary>
/// DTO response sau khi gửi lời mời
/// </summary>
public class InvitationResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? InvitationCode { get; set; }
}
