using CoreApp.Common;
using CoreApp.DTOs;

namespace CoreApp.Interfaces.Services;

public interface IUserService
{
    Task<List<AdminUserDto>> GetAllAsync(CancellationToken ct = default);
    Task<ServiceResult> UpdateStatusAsync(int userId, int currentAdminId, bool isActive, CancellationToken ct = default);
}
