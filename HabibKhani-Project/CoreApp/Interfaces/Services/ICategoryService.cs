using CoreApp.Common;
using CoreApp.DTOs;

namespace CoreApp.Interfaces.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<ServiceResult<CategoryDto>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ServiceResult<CategoryDto>> CreateAsync(SaveCategoryRequestDto request, CancellationToken ct = default);
    Task<ServiceResult<CategoryDto>> UpdateAsync(int id, SaveCategoryRequestDto request, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default);
}
