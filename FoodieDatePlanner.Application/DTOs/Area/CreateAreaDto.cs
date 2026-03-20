namespace FoodieDatePlanner.Application.DTOs.Area;

/// <summary>
/// DTO cho tạo Area mới
/// </summary>
public class CreateAreaDto
{
    public int CoupleId { get; set; }
    public string Name { get; set; } = string.Empty;
}
