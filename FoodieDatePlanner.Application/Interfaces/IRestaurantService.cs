using FoodieDatePlanner.Application.DTOs.Restaurant;
using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Application.Interfaces;

public interface IRestaurantService
{
    Task<IEnumerable<RestaurantDto>> GetRestaurantsAsync(int coupleId, int? areaId = null, 
        RestaurantStatus? status = null, CancellationToken cancellationToken = default);
    Task<RestaurantDto> GetRestaurantByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<RestaurantDto> CreateRestaurantAsync(CreateRestaurantDto dto, CancellationToken cancellationToken = default);
    Task<RestaurantDto> UpdateRestaurantAsync(int id, UpdateRestaurantDto dto, CancellationToken cancellationToken = default);
    Task DeleteRestaurantAsync(int id, CancellationToken cancellationToken = default);
}
