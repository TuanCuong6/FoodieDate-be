using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Application.DTOs.Restaurant;

/// <summary>
/// DTO cho tạo Restaurant mới
/// </summary>
public class CreateRestaurantDto
{
    public int CoupleId { get; set; }
    public int AreaId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Source { get; set; }
    public string? SourceUrl { get; set; }
    public string? Notes { get; set; }
    public RestaurantStatus Status { get; set; } = RestaurantStatus.MuonAn;
    public int CreatedBy { get; set; }
}
