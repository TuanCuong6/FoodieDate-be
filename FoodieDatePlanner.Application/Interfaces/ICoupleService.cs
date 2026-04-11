using FoodieDatePlanner.Application.DTOs.Couple;

namespace FoodieDatePlanner.Application.Interfaces;

/// <summary>
/// Interface cho Couple Service
/// </summary>
public interface ICoupleService
{
    Task<CoupleDetailDto> CreateCoupleAsync(CreateCoupleDto dto, CancellationToken cancellationToken = default);
    Task<CoupleDetailDto> GetCoupleByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<CoupleDetailDto> UpdateCoupleAsync(int coupleId, UpdateCoupleDto dto, CancellationToken cancellationToken = default);
    Task DeleteCoupleAsync(int coupleId, CancellationToken cancellationToken = default);
    Task<InvitationResponseDto> SendInvitationAsync(int userId, InvitationDto dto, CancellationToken cancellationToken = default);
    Task<InvitationResponseDto> AcceptInvitationAsync(int userId, int coupleId, CancellationToken cancellationToken = default);
    Task<InvitationResponseDto> RejectInvitationAsync(int userId, int coupleId, CancellationToken cancellationToken = default);
    Task<CoupleDetailDto?> GetPendingInvitationAsync(int userId, CancellationToken cancellationToken = default);
    Task<CoupleDetailDto?> GetSentInvitationAsync(int userId, CancellationToken cancellationToken = default);
    Task<List<CoupleDetailDto>> GetPendingInvitationsAsync(int userId, CancellationToken cancellationToken = default);
    Task<List<CoupleDetailDto>> GetSentInvitationsAsync(int userId, CancellationToken cancellationToken = default);
    Task<InvitationResponseDto> CancelInvitationAsync(int userId, int coupleId, CancellationToken cancellationToken = default);
}
