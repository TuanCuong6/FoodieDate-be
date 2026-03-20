using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Application.DTOs.Restaurant;

/// <summary>
/// DTO cho Restaurant response
/// </summary>
public class RestaurantDto
{
    public int Id { get; set; }
    public int CoupleId { get; set; }
    public int AreaId { get; set; }
    public string? AreaName { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Source { get; set; }
    public string? SourceUrl { get; set; }
    public string? Notes { get; set; }
    public RestaurantStatus Status { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastVisitDate { get; set; }
}
