using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Entities;
using CoreApp.Enums;
using CoreApp.Interfaces;
using CoreApp.Interfaces.Repositories;
using CoreApp.Interfaces.Services;

namespace CoreApp.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken ct = default)
    {
        string normalizedEmail = request.Email.Trim().ToLowerInvariant();

        if (await _unitOfWork.Users.EmailExistsAsync(normalizedEmail, ct))
        {
            return ServiceResult<AuthResponseDto>.Conflict("این ایمیل قبلاً در سامانه ثبت شده است.");
        }

        User user = new()
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PhoneNumber = request.PhoneNumber.Trim(),
            PasswordHash = _passwordHasher.Hash(request.Password),
            Role = UserRole.Customer,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Users.AddAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        (string token, DateTime expiresAtUtc) = _tokenService.GenerateToken(user);

        return ServiceResult<AuthResponseDto>.Ok(new AuthResponseDto
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            User = EntityMapper.ToProfileDto(user)
        }, "ثبت‌نام با موفقیت انجام شد.", 201);
    }

    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken ct = default)
    {
        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        User? user = await _unitOfWork.Users.GetByEmailAsync(normalizedEmail, ct);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return ServiceResult<AuthResponseDto>.Unauthorized("ایمیل یا رمز عبور نادرست است.");
        }

        if (!user.IsActive)
        {
            return ServiceResult<AuthResponseDto>.Forbidden("حساب کاربری شما غیرفعال شده است. با مدیر سامانه تماس بگیرید.");
        }

        (string token, DateTime expiresAtUtc) = _tokenService.GenerateToken(user);

        return ServiceResult<AuthResponseDto>.Ok(new AuthResponseDto
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            User = EntityMapper.ToProfileDto(user)
        }, "ورود با موفقیت انجام شد.");
    }

    public async Task<ServiceResult<UserProfileDto>> GetProfileAsync(int userId, CancellationToken ct = default)
    {
        User? user = await _unitOfWork.Users.GetByIdAsync(userId, ct);
        if (user is null)
        {
            return ServiceResult<UserProfileDto>.NotFound("کاربر یافت نشد.");
        }

        return ServiceResult<UserProfileDto>.Ok(EntityMapper.ToProfileDto(user));
    }

    public async Task<ServiceResult<UserProfileDto>> UpdateProfileAsync(int userId, UpdateProfileRequestDto request, CancellationToken ct = default)
    {
        User? user = await _unitOfWork.Users.GetByIdAsync(userId, ct);
        if (user is null)
        {
            return ServiceResult<UserProfileDto>.NotFound("کاربر یافت نشد.");
        }

        user.FullName = request.FullName.Trim();
        user.PhoneNumber = request.PhoneNumber.Trim();
        user.DefaultAddress = string.IsNullOrWhiteSpace(request.DefaultAddress)
            ? null
            : request.DefaultAddress.Trim();

        await _unitOfWork.SaveChangesAsync(ct);

        return ServiceResult<UserProfileDto>.Ok(EntityMapper.ToProfileDto(user), "اطلاعات پروفایل با موفقیت ذخیره شد.");
    }

    public async Task<ServiceResult> ChangePasswordAsync(int userId, ChangePasswordRequestDto request, CancellationToken ct = default)
    {
        User? user = await _unitOfWork.Users.GetByIdAsync(userId, ct);
        if (user is null)
        {
            return ServiceResult.NotFound("کاربر یافت نشد.");
        }

        if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            return ServiceResult.Fail("رمز عبور فعلی نادرست است.");
        }

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        await _unitOfWork.SaveChangesAsync(ct);

        return ServiceResult.Ok("رمز عبور با موفقیت تغییر یافت.");
    }
}
