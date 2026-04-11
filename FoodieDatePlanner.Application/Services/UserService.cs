using FoodieDatePlanner.Application.DTOs.User;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Exceptions;

namespace FoodieDatePlanner.Application.Services;

/// <summary>
/// Service xử lý logic cho User
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ICoupleRepository _coupleRepository;

    public UserService(
        IUserRepository userRepository,
        ICoupleRepository coupleRepository)
    {
        _userRepository = userRepository;
        _coupleRepository = coupleRepository;
    }

    public async Task<UserProfileDto> GetProfileAsync(int userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
            throw new NotFoundException("User", userId);

        var hasCouple = await _coupleRepository.UserHasActiveCoupleAsync(userId, cancellationToken);

        return new UserProfileDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            HasCouple = hasCouple
        };
    }

    public async Task<UserProfileDto> UpdateProfileAsync(int userId, UpdateProfileDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user == null)
            throw new NotFoundException("User", userId);

        // Cập nhật tên nếu có
        if (!string.IsNullOrWhiteSpace(dto.Name))
        {
            user.Name = dto.Name;
        }

        // Cập nhật mật khẩu nếu có
        if (!string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            // Kiểm tra current password
            if (string.IsNullOrWhiteSpace(dto.CurrentPassword))
                throw new ValidationException("Vui lòng nhập mật khẩu hiện tại");

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.Password))
                throw new ValidationException("Mật khẩu hiện tại không đúng");

            // Kiểm tra confirm password
            if (dto.NewPassword != dto.ConfirmNewPassword)
                throw new ValidationException("Mật khẩu xác nhận không khớp");

            // Hash password mới
            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        }

        await _userRepository.UpdateAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        var hasCouple = await _coupleRepository.UserHasActiveCoupleAsync(userId, cancellationToken);

        return new UserProfileDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            CreatedAt = user.CreatedAt,
            HasCouple = hasCouple
        };
    }
}
