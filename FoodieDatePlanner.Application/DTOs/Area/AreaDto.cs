namespace FoodieDatePlanner.Application.DTOs.Area;

/// <summary>
/// DTO cho Area response
/// </summary>
public class AreaDto
{
    public int Id { get; set; }
    public int CoupleId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
