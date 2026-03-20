using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Application.DTOs.Restaurant;

/// <summary>
/// DTO cho cập nhật Restaurant
/// </summary>
public class UpdateRestaurantDto
{
    public string? Name { get; set; }
    public int? AreaId { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Notes { get; set; }
    public RestaurantStatus? Status { get; set; }
}
