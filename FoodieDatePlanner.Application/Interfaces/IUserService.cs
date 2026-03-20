using FoodieDatePlanner.Application.DTOs.User;

namespace FoodieDatePlanner.Application.Interfaces;

/// <summary>
/// Interface cho User Service
/// </summary>
public interface IUserService
{
    Task<UserProfileDto> GetProfileAsync(int userId, CancellationToken cancellationToken = default);
    Task<UserProfileDto> UpdateProfileAsync(int userId, UpdateProfileDto dto, CancellationToken cancellationToken = default);
}
