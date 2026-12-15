using CoreApp.Common;
using CoreApp.DTOs;

namespace CoreApp.Interfaces.Services;

public interface IAuthService
{
    Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken ct = default);
    Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken ct = default);
    Task<ServiceResult<UserProfileDto>> GetProfileAsync(int userId, CancellationToken ct = default);
    Task<ServiceResult<UserProfileDto>> UpdateProfileAsync(int userId, UpdateProfileRequestDto request, CancellationToken ct = default);
    Task<ServiceResult> ChangePasswordAsync(int userId, ChangePasswordRequestDto request, CancellationToken ct = default);
}
