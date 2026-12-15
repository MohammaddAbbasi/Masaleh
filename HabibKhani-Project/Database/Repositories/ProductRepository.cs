using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Entities;
using CoreApp.Interfaces.Repositories;
using Database.Context;
using Microsoft.EntityFrameworkCore;

namespace Database.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly MasalehDbContext _context;

    public ProductRepository(MasalehDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Product>> SearchAsync(ProductQueryDto query, CancellationToken ct = default)
    {
        IQueryable<Product> q = _context.Products
            .AsNoTracking()
            .Include(p => p.Category);

        if (!query.IncludeInactive)
        {
            q = q.Where(p => p.IsActive && p.Category.IsActive);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string term = query.Search.Trim().ToLower();
            q = q.Where(p =>
                p.Name.ToLower().Contains(term) ||
                p.Brand.ToLower().Contains(term) ||
                p.Sku.ToLower().Contains(term) ||
                p.ShortDescription.ToLower().Contains(term) ||
                p.Category.Name.ToLower().Contains(term));
        }

        if (query.CategoryId.HasValue && query.CategoryId.Value > 0)
        {
            q = q.Where(p => p.CategoryId == query.CategoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Brand))
        {
            string brand = query.Brand.Trim();
            q = q.Where(p => p.Brand == brand);
        }

        if (query.MinPrice.HasValue)
        {
            q = q.Where(p => p.Price >= query.MinPrice.Value);
        }

        if (query.MaxPrice.HasValue)
        {
            q = q.Where(p => p.Price <= query.MaxPrice.Value);
        }

        if (query.InStockOnly == true)
        {
            q = q.Where(p => p.StockQuantity > 0);
        }

        if (query.FeaturedOnly == true)
        {
            q = q.Where(p => p.IsFeatured);
        }

        int totalCount = await q.CountAsync(ct);

        q = (query.SortBy ?? "newest").ToLowerInvariant() switch
        {
            "price_asc" => q.OrderBy(p => p.Price).ThenBy(p => p.Id),
            "price_desc" => q.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            "stock_desc" => q.OrderByDescending(p => p.StockQuantity).ThenBy(p => p.Name),
            "name_asc" => q.OrderBy(p => p.Name).ThenBy(p => p.Id),
            _ => q.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.CreatedAt).ThenByDescending(p => p.Id)
        };

        List<Product> items = await q
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return new PagedResult<Product>
        {
            Items = items,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public Task<Product?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
    {
        return _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Specifications)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public Task<Product?> GetByIdForUpdateAsync(int id, CancellationToken ct = default)
    {
        return _context.Products
            .Include(p => p.Category)
            .Include(p => p.Specifications)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default)
    {
        return _context.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Sku == sku, ct);
    }

    public Task<List<Product>> GetByIdsWithDetailsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        List<int> idList = ids.Distinct().ToList();
        return _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Specifications)
            .Where(p => idList.Contains(p.Id))
            .ToListAsync(ct);
    }

    public Task<List<Product>> GetByIdsForUpdateAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        List<int> idList = ids.Distinct().ToList();
        return _context.Products
            .Where(p => idList.Contains(p.Id))
            .ToListAsync(ct);
    }

    public Task<List<Product>> GetRelatedAsync(int categoryId, int excludeProductId, int count, CancellationToken ct = default)
    {
        return _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.CategoryId == categoryId && p.Id != excludeProductId)
            .OrderByDescending(p => p.IsFeatured)
            .ThenByDescending(p => p.StockQuantity)
            .Take(count)
            .ToListAsync(ct);
    }

    public Task<List<string>> GetDistinctBrandsAsync(CancellationToken ct = default)
    {
        return _context.Products
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Select(p => p.Brand)
            .Distinct()
            .OrderBy(b => b)
            .ToListAsync(ct);
    }

    public Task<bool> SkuExistsAsync(string sku, int? excludeId = null, CancellationToken ct = default)
    {
        return _context.Products.AnyAsync(p => p.Sku == sku && (!excludeId.HasValue || p.Id != excludeId.Value), ct);
    }

    public Task<bool> IsReferencedInOrdersAsync(int productId, CancellationToken ct = default)
    {
        return _context.OrderItems.AnyAsync(i => i.ProductId == productId, ct);
    }

    public Task<int> CountActiveAsync(CancellationToken ct = default)
    {
        return _context.Products.CountAsync(p => p.IsActive, ct);
    }

    public Task<int> CountLowStockAsync(CancellationToken ct = default)
    {
        return _context.Products.CountAsync(p => p.IsActive && p.StockQuantity > 0 && p.StockQuantity <= p.MinStockAlert, ct);
    }

    public Task<int> CountOutOfStockAsync(CancellationToken ct = default)
    {
        return _context.Products.CountAsync(p => p.IsActive && p.StockQuantity == 0, ct);
    }

    public Task<List<Product>> GetLowStockProductsAsync(int take, CancellationToken ct = default)
    {
        return _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.StockQuantity <= p.MinStockAlert)
            .OrderBy(p => p.StockQuantity)
            .ThenBy(p => p.Name)
            .Take(take)
            .ToListAsync(ct);
    }

    public Task AddAsync(Product product, CancellationToken ct = default)
    {
        return _context.Products.AddAsync(product, ct).AsTask();
    }

    public void Remove(Product product)
    {
        _context.Products.Remove(product);
    }

    public void RemoveSpecifications(IEnumerable<ProductSpecification> specifications)
    {
        _context.ProductSpecifications.RemoveRange(specifications);
    }
}
