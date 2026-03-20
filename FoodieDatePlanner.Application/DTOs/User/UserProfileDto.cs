namespace FoodieDatePlanner.Application.DTOs.User;

/// <summary>
/// DTO thông tin profile người dùng
/// </summary>
public class UserProfileDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool HasCouple { get; set; }
}
