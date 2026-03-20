namespace FoodieDatePlanner.Application.DTOs.Couple;

/// <summary>
/// DTO để tạo cặp đôi mới
/// </summary>
public class CreateCoupleDto
{
    public int User1Id { get; set; }
    public int User2Id { get; set; }
    public string? CoupleName { get; set; }
}
