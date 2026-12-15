using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Entities;

namespace CoreApp.Interfaces.Repositories;

public interface IProductRepository
{
    Task<PagedResult<Product>> SearchAsync(ProductQueryDto query, CancellationToken ct = default);
    Task<Product?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<Product?> GetByIdForUpdateAsync(int id, CancellationToken ct = default);
    Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default);
    Task<List<Product>> GetByIdsWithDetailsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<List<Product>> GetByIdsForUpdateAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<List<Product>> GetRelatedAsync(int categoryId, int excludeProductId, int count, CancellationToken ct = default);
    Task<List<string>> GetDistinctBrandsAsync(CancellationToken ct = default);
    Task<bool> SkuExistsAsync(string sku, int? excludeId = null, CancellationToken ct = default);
    Task<bool> IsReferencedInOrdersAsync(int productId, CancellationToken ct = default);
    Task<int> CountActiveAsync(CancellationToken ct = default);
    Task<int> CountLowStockAsync(CancellationToken ct = default);
    Task<int> CountOutOfStockAsync(CancellationToken ct = default);
    Task<List<Product>> GetLowStockProductsAsync(int take, CancellationToken ct = default);
    Task AddAsync(Product product, CancellationToken ct = default);
    void Remove(Product product);
    void RemoveSpecifications(IEnumerable<ProductSpecification> specifications);
}
