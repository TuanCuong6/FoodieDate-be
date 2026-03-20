using AutoMapper;
using FoodieDatePlanner.Application.DTOs.Auth;
using FoodieDatePlanner.Application.Interfaces;
using FoodieDatePlanner.Domain.Entities;
using FoodieDatePlanner.Domain.Exceptions;

namespace FoodieDatePlanner.Application.Services;

/// <summary>
/// Service xử lý authentication logic
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IMapper _mapper;

    public AuthService(
        IUserRepository userRepository,
        IJwtTokenGenerator jwtTokenGenerator,
        IMapper mapper)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _mapper = mapper;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default)
    {
        // Kiểm tra email đã tồn tại
        if (await EmailExistsAsync(dto.Email, cancellationToken))
            throw new ValidationException("Email đã được sử dụng");

        // Kiểm tra password match
        if (dto.Password != dto.ConfirmPassword)
            throw new ValidationException("Mật khẩu xác nhận không khớp");

        // Hash password
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        // Tạo user mới
        var user = new User
        {
            Name = dto.Name,
            Email = dto.Email,
            Password = hashedPassword
        };

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        // Generate token
        var token = _jwtTokenGenerator.GenerateToken(user);

        // Get couple info if exists
        var couple = await _userRepository.GetCoupleByUserIdAsync(user.Id, cancellationToken);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Token = token,
            Couple = couple != null ? new CoupleDto
            {
                Id = couple.Id,
                User1Id = couple.User1Id,
                User2Id = couple.User2Id,
                CoupleName = couple.CoupleName
            } : null
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
    {
        // Tìm user theo email
        var user = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);
        if (user == null)
            throw new ValidationException("Email hoặc mật khẩu không đúng");

        // Verify password
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
            throw new ValidationException("Email hoặc mật khẩu không đúng");

        // Generate token
        var token = _jwtTokenGenerator.GenerateToken(user);

        // Get couple info if exists
        var couple = await _userRepository.GetCoupleByUserIdAsync(user.Id, cancellationToken);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Name = user.Name,
            Email = user.Email,
            Token = token,
            Couple = couple != null ? new CoupleDto
            {
                Id = couple.Id,
                User1Id = couple.User1Id,
                User2Id = couple.User2Id,
                CoupleName = couple.CoupleName
            } : null
        };
    }

    public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
        return user != null;
    }
}
