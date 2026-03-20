using FoodieDatePlanner.Application.DTOs.Area;

namespace FoodieDatePlanner.Application.Interfaces;

/// <summary>
/// Interface cho Area Service - tuân theo Dependency Inversion Principle
/// </summary>
public interface IAreaService
{
    Task<IEnumerable<AreaDto>> GetAreasByCoupleAsync(int coupleId, CancellationToken cancellationToken = default);
    Task<AreaDto> GetAreaByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<AreaDto> CreateAreaAsync(CreateAreaDto dto, CancellationToken cancellationToken = default);
    Task<AreaDto> UpdateAreaAsync(int id, UpdateAreaDto dto, CancellationToken cancellationToken = default);
    Task DeleteAreaAsync(int id, CancellationToken cancellationToken = default);
}
