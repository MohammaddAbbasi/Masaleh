using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Entities;
using CoreApp.Interfaces.Repositories;
using CoreApp.Interfaces.Services;

namespace CoreApp.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<List<AdminUserDto>> GetAllAsync(CancellationToken ct = default)
    {
        return _unitOfWork.Users.GetAllWithOrderCountAsync(ct);
    }

    public async Task<ServiceResult> UpdateStatusAsync(int userId, int currentAdminId, bool isActive, CancellationToken ct = default)
    {
        if (userId == currentAdminId && !isActive)
        {
            return ServiceResult.Fail("نمی‌توانید حساب کاربری مدیر فعلی خود را غیرفعال کنید.");
        }

        User? user = await _unitOfWork.Users.GetByIdAsync(userId, ct);
        if (user is null)
        {
            return ServiceResult.NotFound("کاربر مورد نظر یافت نشد.");
        }

        user.IsActive = isActive;
        await _unitOfWork.SaveChangesAsync(ct);

        return ServiceResult.Ok(isActive ? "کاربر فعال شد." : "کاربر غیرفعال شد.");
    }
}
