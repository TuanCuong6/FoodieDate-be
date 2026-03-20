using FoodieDatePlanner.Domain.Entities;

namespace FoodieDatePlanner.Application.Interfaces;

/// <summary>
/// Repository interface cho Area với các method đặc thù
/// </summary>
public interface IAreaRepository : IRepository<Area>
{
    Task<IEnumerable<Area>> GetByCoupleIdAsync(int coupleId, CancellationToken cancellationToken = default);
    Task<Area?> GetByNameAndCoupleAsync(string name, int coupleId, CancellationToken cancellationToken = default);
}
