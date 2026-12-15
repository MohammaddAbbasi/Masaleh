using CoreApp.DTOs;
using CoreApp.Entities;
using CoreApp.Interfaces.Repositories;
using Database.Context;
using Microsoft.EntityFrameworkCore;

namespace Database.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly MasalehDbContext _context;

    public CategoryRepository(MasalehDbContext context)
    {
        _context = context;
    }

    public Task<List<CategoryDto>> GetAllWithCountsAsync(bool includeInactive, CancellationToken ct = default)
    {
        IQueryable<Category> query = _context.Categories.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(c => c.IsActive);
        }

        return query
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                IconName = c.IconName,
                DisplayOrder = c.DisplayOrder,
                IsActive = c.IsActive,
                ProductCount = includeInactive
                    ? c.Products.Count
                    : c.Products.Count(p => p.IsActive)
            })
            .ToListAsync(ct);
    }

    public Task<Category?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return _context.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken ct = default)
    {
        return _context.Categories.AnyAsync(c => c.Name == name && (!excludeId.HasValue || c.Id != excludeId.Value), ct);
    }

    public Task<bool> SlugExistsAsync(string slug, int? excludeId = null, CancellationToken ct = default)
    {
        return _context.Categories.AnyAsync(c => c.Slug == slug && (!excludeId.HasValue || c.Id != excludeId.Value), ct);
    }

    public Task<bool> HasProductsAsync(int categoryId, CancellationToken ct = default)
    {
        return _context.Products.AnyAsync(p => p.CategoryId == categoryId, ct);
    }

    public Task<List<CategoryStatDto>> GetStatsAsync(CancellationToken ct = default)
    {
        return _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new CategoryStatDto
            {
                CategoryId = c.Id,
                CategoryName = c.Name,
                ProductCount = c.Products.Count(p => p.IsActive),
                TotalStock = c.Products.Where(p => p.IsActive).Sum(p => (int?)p.StockQuantity) ?? 0
            })
            .ToListAsync(ct);
    }

    public Task AddAsync(Category category, CancellationToken ct = default)
    {
        return _context.Categories.AddAsync(category, ct).AsTask();
    }

    public void Remove(Category category)
    {
        _context.Categories.Remove(category);
    }
}
