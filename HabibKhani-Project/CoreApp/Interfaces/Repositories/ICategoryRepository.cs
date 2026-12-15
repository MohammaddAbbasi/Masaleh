using CoreApp.DTOs;
using CoreApp.Entities;

namespace CoreApp.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<List<CategoryDto>> GetAllWithCountsAsync(bool includeInactive, CancellationToken ct = default);
    Task<Category?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken ct = default);
    Task<bool> SlugExistsAsync(string slug, int? excludeId = null, CancellationToken ct = default);
    Task<bool> HasProductsAsync(int categoryId, CancellationToken ct = default);
    Task<List<CategoryStatDto>> GetStatsAsync(CancellationToken ct = default);
    Task AddAsync(Category category, CancellationToken ct = default);
    void Remove(Category category);
}
