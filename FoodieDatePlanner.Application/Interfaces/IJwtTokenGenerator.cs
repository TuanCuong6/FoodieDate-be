using FoodieDatePlanner.Domain.Entities;

namespace FoodieDatePlanner.Application.Interfaces;

/// <summary>
/// Interface cho JWT token generation
/// </summary>
public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
