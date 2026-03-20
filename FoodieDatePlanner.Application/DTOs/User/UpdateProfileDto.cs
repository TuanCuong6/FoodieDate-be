namespace FoodieDatePlanner.Application.DTOs.User;

/// <summary>
/// DTO để cập nhật profile người dùng
/// </summary>
public class UpdateProfileDto
{
    public string? Name { get; set; }
    public string? CurrentPassword { get; set; }
    public string? NewPassword { get; set; }
    public string? ConfirmNewPassword { get; set; }
}
