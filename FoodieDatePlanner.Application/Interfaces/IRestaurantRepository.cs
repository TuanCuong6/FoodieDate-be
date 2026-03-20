using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Enums;

namespace FoodieDatePlanner.Application.Interfaces;

/// <summary>
/// Repository interface cho Restaurant với các method đặc thù
/// </summary>
public interface IRestaurantRepository : IRepository<Restaurant>
{
    Task<IEnumerable<Restaurant>> GetByCoupleIdAsync(int coupleId, int? areaId = null, 
        RestaurantStatus? status = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Restaurant>> GetWithAreaInfoAsync(int coupleId, int? areaId = null, 
        RestaurantStatus? status = null, CancellationToken cancellationToken = default);
}
