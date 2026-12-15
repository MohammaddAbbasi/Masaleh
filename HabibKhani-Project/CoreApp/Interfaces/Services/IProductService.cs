using CoreApp.Common;
using CoreApp.DTOs;

namespace CoreApp.Interfaces.Services;

public interface IProductService
{
    Task<PagedResult<ProductSummaryDto>> SearchAsync(ProductQueryDto query, CancellationToken ct = default);
    Task<ServiceResult<ProductDetailDto>> GetByIdAsync(int id, bool includeInactive = false, CancellationToken ct = default);
    Task<List<ProductDetailDto>> CompareAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<List<ProductSummaryDto>> GetRelatedAsync(int productId, int count = 4, CancellationToken ct = default);
    Task<List<string>> GetBrandsAsync(CancellationToken ct = default);
    Task<ServiceResult<ProductDetailDto>> CreateAsync(SaveProductRequestDto request, CancellationToken ct = default);
    Task<ServiceResult<ProductDetailDto>> UpdateAsync(int id, SaveProductRequestDto request, CancellationToken ct = default);
    Task<ServiceResult<ProductSummaryDto>> UpdateInventoryAsync(int id, UpdateInventoryRequestDto request, CancellationToken ct = default);
    Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default);
}
