using AutoMapper;
using FoodieDatePlanner.Application.DTOs.Couple;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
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
            CoupleName = dto.CoupleName
        };

        await _coupleRepository.AddAsync(couple, cancellationToken);
        await _coupleRepository.SaveChangesAsync(cancellationToken);

        // Load lại với users
        var createdCouple = await _coupleRepository.GetByIdWithUsersAsync(couple.Id, cancellationToken);
        
        return new CoupleDetailDto
        {
            Id = createdCouple!.Id,
            User1Id = createdCouple.User1Id,
            User2Id = createdCouple.User2Id,
            CoupleName = createdCouple.CoupleName,
            CreatedAt = createdCouple.CreatedAt,
            User1 = new UserInfoDto
            {
                Id = createdCouple.User1.Id,
                Name = createdCouple.User1.Name,
                Email = createdCouple.User1.Email
            },
            User2 = new UserInfoDto
            {
                Id = createdCouple.User2.Id,
                Name = createdCouple.User2.Name,
                Email = createdCouple.User2.Email
            }
        };
    }

    public async Task<CoupleDetailDto> GetCoupleByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        var couple = await _coupleRepository.GetByUserIdAsync(userId, cancellationToken);
        if (couple == null)
            throw new NotFoundException("Couple", userId);

        return new CoupleDetailDto
        {
            Id = couple.Id,
            User1Id = couple.User1Id,
            User2Id = couple.User2Id,
            CoupleName = couple.CoupleName,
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

    public async Task<CoupleDetailDto> UpdateCoupleAsync(int coupleId, UpdateCoupleDto dto, CancellationToken cancellationToken = default)
    {
        var couple = await _coupleRepository.GetByIdWithUsersAsync(coupleId, cancellationToken);
        if (couple == null)
            throw new NotFoundException("Couple", coupleId);

        // Cập nhật thông tin
        couple.CoupleName = dto.CoupleName;

        await _coupleRepository.UpdateAsync(couple, cancellationToken);
        await _coupleRepository.SaveChangesAsync(cancellationToken);

        return new CoupleDetailDto
        {
            Id = couple.Id,
            User1Id = couple.User1Id,
            User2Id = couple.User2Id,
            CoupleName = couple.CoupleName,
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
        // Kiểm tra user hiện tại đã có couple chưa
        if (await _coupleRepository.UserHasCoupleAsync(userId, cancellationToken))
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

        // Kiểm tra partner đã có couple chưa
        if (await _coupleRepository.UserHasCoupleAsync(partner.Id, cancellationToken))
        {
            return new InvitationResponseDto
            {
                Success = false,
                Message = "Đối phương đã có cặp đôi"
            };
        }

        // Tạo couple ngay (simplified version - không cần invitation code)
        var createDto = new CreateCoupleDto
        {
            User1Id = userId,
            User2Id = partner.Id,
            CoupleName = dto.CoupleName
        };

        await CreateCoupleAsync(createDto, cancellationToken);

        return new InvitationResponseDto
        {
            Success = true,
            Message = "Đã tạo cặp đôi thành công"
        };
    }
}
