using AutoMapper;
using FoodieDatePlanner.Application.DTOs.Couple;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Enums;
using FoodieDatePlanner.Domain.Exceptions;

namespace FoodieDatePlanner.Application.Services;

/// <summary>
/// Service xử lý logic cho Couple
/// </summary>
public class CoupleService : ICoupleService
{
    private readonly ICoupleRepository _coupleRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public CoupleService(
        ICoupleRepository coupleRepository,
        IUserRepository userRepository,
        IMapper mapper)
    {
        _coupleRepository = coupleRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<CoupleDetailDto> CreateCoupleAsync(CreateCoupleDto dto, CancellationToken cancellationToken = default)
    {
        // Kiểm tra user1 tồn tại
        var user1 = await _userRepository.GetByIdAsync(dto.User1Id, cancellationToken);
        if (user1 == null)
            throw new NotFoundException("User", dto.User1Id);

        // Kiểm tra user2 tồn tại
        var user2 = await _userRepository.GetByIdAsync(dto.User2Id, cancellationToken);
        if (user2 == null)
            throw new NotFoundException("User", dto.User2Id);

        // Kiểm tra user1 đã có couple chưa
        if (await _coupleRepository.UserHasCoupleAsync(dto.User1Id, cancellationToken))
            throw new ValidationException("Người dùng đã có cặp đôi");

        // Kiểm tra user2 đã có couple chưa
        if (await _coupleRepository.UserHasCoupleAsync(dto.User2Id, cancellationToken))
            throw new ValidationException("Đối phương đã có cặp đôi");

        // Tạo couple mới
        var couple = new Couple
        {
            User1Id = dto.User1Id,
            User2Id = dto.User2Id,
            CoupleName = dto.CoupleName,
            Status = CoupleStatus.Active
        };

        await _coupleRepository.AddAsync(couple, cancellationToken);
        await _coupleRepository.SaveChangesAsync(cancellationToken);

        // Load lại với users
        var createdCouple = await _coupleRepository.GetByIdWithUsersAsync(couple.Id, cancellationToken);
        
        return MapToCoupleDetailDto(createdCouple!);
    }

    public async Task<CoupleDetailDto> GetCoupleByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        var couple = await _coupleRepository.GetActiveByUserIdAsync(userId, cancellationToken);
        if (couple == null)
            throw new NotFoundException("Couple", userId);

        return MapToCoupleDetailDto(couple);
    }

    public async Task<CoupleDetailDto> UpdateCoupleAsync(int coupleId, UpdateCoupleDto dto, CancellationToken cancellationToken = default)
    {
        var couple = await _coupleRepository.GetByIdWithUsersAsync(coupleId, cancellationToken);
        if (couple == null)
            throw new NotFoundException("Couple", coupleId);

        // Cập nhật thông tin
        couple.CoupleName = dto.CoupleName;

        await _coupleRepository.UpdateAsync(couple, cancellationToken);
        await _coupleRepository.SaveChangesAsync(cancellationToken);

        return MapToCoupleDetailDto(couple);
    }

    public async Task DeleteCoupleAsync(int coupleId, CancellationToken cancellationToken = default)
    {
        var couple = await _coupleRepository.GetByIdAsync(coupleId, cancellationToken);
        if (couple == null)
            throw new NotFoundException("Couple", coupleId);

        await _coupleRepository.DeleteAsync(couple, cancellationToken);
        await _coupleRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<InvitationResponseDto> SendInvitationAsync(int userId, InvitationDto dto, CancellationToken cancellationToken = default)
    {
        // Chỉ chặn khi user đã có couple Active
        if (await _coupleRepository.UserHasActiveCoupleAsync(userId, cancellationToken))
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Bạn đã có cặp đôi"
            };
        }

        // Tìm partner theo email
        var partner = await _userRepository.GetByEmailAsync(dto.PartnerEmail, cancellationToken);
        if (partner == null)
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Không tìm thấy người dùng với email này"
            };
        }

        // Chỉ chặn khi partner đã có couple Active
        if (await _coupleRepository.UserHasActiveCoupleAsync(partner.Id, cancellationToken))
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Đối phương đã có cặp đôi"
            };
        }

        // Không cho gửi trùng nếu đã có pending cùng cặp (userId -> partner.Id)
        var existingPending = await _coupleRepository.GetPendingInvitationBetweenUsersAsync(userId, partner.Id, cancellationToken);
        if (existingPending != null)
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Bạn đã gửi lời mời trước đó. Vui lòng chờ đối phương phản hồi."
            };
        }

        // Xử lý mời chéo: nếu đối phương đã gửi pending cho mình thì yêu cầu mình phản hồi, không tự tạo pending mới
        var reversePending = await _coupleRepository.GetPendingInvitationBetweenUsersAsync(partner.Id, userId, cancellationToken);
        if (reversePending != null)
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Người này đã gửi lời mời cho bạn. Vui lòng vào Hồ sơ để chấp nhận hoặc từ chối."
            };
        }

        // Tạo couple với status Pending
        var couple = new Couple
        {
            User1Id = userId,
            User2Id = partner.Id,
            CoupleName = dto.CoupleName,
            Status = CoupleStatus.Pending
        };

        await _coupleRepository.AddAsync(couple, cancellationToken);
        await _coupleRepository.SaveChangesAsync(cancellationToken);

        return new InvitationResponseDto
        {
            Success = true,
            Message = "Đã gửi lời mời thành công. Đang chờ đối phương xác nhận."
        };
    }

    public async Task<InvitationResponseDto> AcceptInvitationAsync(int userId, int coupleId, CancellationToken cancellationToken = default)
    {
        var couple = await _coupleRepository.GetByIdWithUsersAsync(coupleId, cancellationToken);
        if (couple == null)
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Không tìm thấy lời mời"
            };
        }

        // Kiểm tra user có phải là User2 không (người được mời)
        if (couple.User2Id != userId)
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Bạn không có quyền xác nhận lời mời này"
            };
        }

        // Kiểm tra status
        if (couple.Status != CoupleStatus.Pending)
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Lời mời này đã được xử lý"
            };
        }

        // Chuyển status thành Active
        couple.Status = CoupleStatus.Active;
        await _coupleRepository.UpdateAsync(couple, cancellationToken);
        await _coupleRepository.SaveChangesAsync(cancellationToken);

        return new InvitationResponseDto
        {
            Success = true,
            Message = "Đã chấp nhận lời mời. Chúc mừng bạn đã có cặp đôi!"
        };
    }

    public async Task<InvitationResponseDto> RejectInvitationAsync(int userId, int coupleId, CancellationToken cancellationToken = default)
    {
        var couple = await _coupleRepository.GetByIdAsync(coupleId, cancellationToken);
        if (couple == null)
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Không tìm thấy lời mời"
            };
        }

        // Kiểm tra user có phải là User2 không (người được mời)
        if (couple.User2Id != userId)
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Bạn không có quyền từ chối lời mời này"
            };
        }

        // Kiểm tra status
        if (couple.Status != CoupleStatus.Pending)
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Lời mời này đã được xử lý"
            };
        }

        // Set status = Rejected thay vì xóa
        couple.Status = CoupleStatus.Rejected;
        await _coupleRepository.UpdateAsync(couple, cancellationToken);
        await _coupleRepository.SaveChangesAsync(cancellationToken);

        return new InvitationResponseDto
        {
            Success = true,
            Message = "Đã từ chối lời mời"
        };
    }

    public async Task<CoupleDetailDto?> GetPendingInvitationAsync(int userId, CancellationToken cancellationToken = default)
    {
        var couple = await _coupleRepository.GetLatestPendingReceivedInvitationAsync(userId, cancellationToken);
        return couple == null ? null : MapToCoupleDetailDto(couple);
    }

    public async Task<CoupleDetailDto?> GetSentInvitationAsync(int userId, CancellationToken cancellationToken = default)
    {
        var couple = await _coupleRepository.GetLatestSentInvitationAsync(userId, cancellationToken);
        return couple == null ? null : MapToCoupleDetailDto(couple);
    }

    public async Task<List<CoupleDetailDto>> GetPendingInvitationsAsync(int userId, CancellationToken cancellationToken = default)
    {
        var couples = await _coupleRepository.GetPendingReceivedInvitationsAsync(userId, cancellationToken);
        return couples.Select(MapToCoupleDetailDto).ToList();
    }

    public async Task<List<CoupleDetailDto>> GetSentInvitationsAsync(int userId, CancellationToken cancellationToken = default)
    {
        var couples = await _coupleRepository.GetSentInvitationsAsync(userId, cancellationToken);
        return couples.Select(MapToCoupleDetailDto).ToList();
    }

    public async Task<InvitationResponseDto> CancelInvitationAsync(int userId, int coupleId, CancellationToken cancellationToken = default)
    {
        var couple = await _coupleRepository.GetByIdAsync(coupleId, cancellationToken);
        if (couple == null)
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Không tìm thấy lời mời"
            };
        }

        // Kiểm tra user có phải là User1 không (người gửi)
        if (couple.User1Id != userId)
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Bạn không có quyền hủy lời mời này"
            };
        }

        // Xóa couple
        await _coupleRepository.DeleteAsync(couple, cancellationToken);
        await _coupleRepository.SaveChangesAsync(cancellationToken);

        return new InvitationResponseDto
        {
            Success = true,
            Message = "Đã hủy lời mời"
        };
    }

    private CoupleDetailDto MapToCoupleDetailDto(Couple couple)
    {
        return new CoupleDetailDto
        {
            Id = couple.Id,
            User1Id = couple.User1Id,
            User2Id = couple.User2Id,
            CoupleName = couple.CoupleName,
            Status = couple.Status,
            CreatedAt = couple.CreatedAt,
            User1 = new UserInfoDto
            {
                Id = couple.User1.Id,
                Name = couple.User1.Name,
                Email = couple.User1.Email
            },
            User2 = new UserInfoDto
            {
                Id = couple.User2.Id,
                Name = couple.User2.Name,
                Email = couple.User2.Email
            }
        };
    }
}
