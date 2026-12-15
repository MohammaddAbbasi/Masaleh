using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Entities;
using CoreApp.Interfaces.Repositories;
using CoreApp.Interfaces.Services;

namespace CoreApp.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<ProductSummaryDto>> SearchAsync(ProductQueryDto query, CancellationToken ct = default)
    {
        query.Page = Math.Max(1, query.Page);
        query.PageSize = Math.Clamp(query.PageSize, 1, 60);

        PagedResult<Product> paged = await _unitOfWork.Products.SearchAsync(query, ct);

        return new PagedResult<ProductSummaryDto>
        {
            Items = paged.Items.Select(EntityMapper.ToSummaryDto).ToList(),
            TotalCount = paged.TotalCount,
            Page = paged.Page,
            PageSize = paged.PageSize
        };
    }

    public async Task<ServiceResult<ProductDetailDto>> GetByIdAsync(int id, bool includeInactive = false, CancellationToken ct = default)
    {
        Product? product = await _unitOfWork.Products.GetByIdWithDetailsAsync(id, ct);
        if (product is null || (!includeInactive && !product.IsActive))
        {
            return ServiceResult<ProductDetailDto>.NotFound("محصول مورد نظر یافت نشد.");
        }

        return ServiceResult<ProductDetailDto>.Ok(EntityMapper.ToDetailDto(product));
    }

    public async Task<List<ProductDetailDto>> CompareAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        List<int> distinctIds = ids.Where(id => id > 0).Distinct().Take(4).ToList();
        if (distinctIds.Count == 0)
        {
            return new List<ProductDetailDto>();
        }

        List<Product> products = await _unitOfWork.Products.GetByIdsWithDetailsAsync(distinctIds, ct);
        Dictionary<int, Product> map = products.Where(p => p.IsActive).ToDictionary(p => p.Id);

        List<ProductDetailDto> ordered = new();
        foreach (int id in distinctIds)
        {
            if (map.TryGetValue(id, out Product? product))
            {
                ordered.Add(EntityMapper.ToDetailDto(product));
            }
        }

        return ordered;
    }

    public async Task<List<ProductSummaryDto>> GetRelatedAsync(int productId, int count = 4, CancellationToken ct = default)
    {
        Product? product = await _unitOfWork.Products.GetByIdWithDetailsAsync(productId, ct);
        if (product is null)
        {
            return new List<ProductSummaryDto>();
        }

        List<Product> related = await _unitOfWork.Products.GetRelatedAsync(product.CategoryId, productId, Math.Clamp(count, 1, 8), ct);
        return related.Select(EntityMapper.ToSummaryDto).ToList();
    }

    public Task<List<string>> GetBrandsAsync(CancellationToken ct = default)
    {
        return _unitOfWork.Products.GetDistinctBrandsAsync(ct);
    }

    public async Task<ServiceResult<ProductDetailDto>> CreateAsync(SaveProductRequestDto request, CancellationToken ct = default)
    {
        Category? category = await _unitOfWork.Categories.GetByIdAsync(request.CategoryId, ct);
        if (category is null)
        {
            return ServiceResult<ProductDetailDto>.Fail("دسته‌بندی انتخاب‌شده معتبر نیست.");
        }

        string sku = request.Sku.Trim().ToUpperInvariant();
        if (await _unitOfWork.Products.SkuExistsAsync(sku, null, ct))
        {
            return ServiceResult<ProductDetailDto>.Conflict("محصولی با این کد کالا (SKU) قبلاً ثبت شده است.");
        }

        DateTime now = DateTime.UtcNow;
        Product product = new()
        {
            CategoryId = request.CategoryId,
            Sku = sku,
            Name = request.Name.Trim(),
            Brand = request.Brand.Trim(),
            Unit = request.Unit.Trim(),
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            MinStockAlert = request.MinStockAlert,
            WeightKg = request.WeightKg,
            ShortDescription = request.ShortDescription.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim(),
            IsFeatured = request.IsFeatured,
            IsActive = request.IsActive,
            CreatedAt = now,
            UpdatedAt = now
        };

        int order = 0;
        foreach (ProductSpecificationDto spec in request.Specifications.Where(s => !string.IsNullOrWhiteSpace(s.Name) && !string.IsNullOrWhiteSpace(s.Value)))
        {
            product.Specifications.Add(new ProductSpecification
            {
                Name = spec.Name.Trim(),
                Value = spec.Value.Trim(),
                Unit = string.IsNullOrWhiteSpace(spec.Unit) ? null : spec.Unit.Trim(),
                DisplayOrder = spec.DisplayOrder > 0 ? spec.DisplayOrder : ++order
            });
        }

        await _unitOfWork.Products.AddAsync(product, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        Product? created = await _unitOfWork.Products.GetByIdWithDetailsAsync(product.Id, ct);
        return ServiceResult<ProductDetailDto>.Ok(
            EntityMapper.ToDetailDto(created ?? product),
            "محصول جدید با موفقیت ثبت شد.",
            201);
    }

    public async Task<ServiceResult<ProductDetailDto>> UpdateAsync(int id, SaveProductRequestDto request, CancellationToken ct = default)
    {
        Product? product = await _unitOfWork.Products.GetByIdForUpdateAsync(id, ct);
        if (product is null)
        {
            return ServiceResult<ProductDetailDto>.NotFound("محصول مورد نظر یافت نشد.");
        }

        Category? category = await _unitOfWork.Categories.GetByIdAsync(request.CategoryId, ct);
        if (category is null)
        {
            return ServiceResult<ProductDetailDto>.Fail("دسته‌بندی انتخاب‌شده معتبر نیست.");
        }

        string sku = request.Sku.Trim().ToUpperInvariant();
        if (await _unitOfWork.Products.SkuExistsAsync(sku, id, ct))
        {
            return ServiceResult<ProductDetailDto>.Conflict("محصول دیگری با این کد کالا (SKU) وجود دارد.");
        }

        product.CategoryId = request.CategoryId;
        product.Sku = sku;
        product.Name = request.Name.Trim();
        product.Brand = request.Brand.Trim();
        product.Unit = request.Unit.Trim();
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        product.MinStockAlert = request.MinStockAlert;
        product.WeightKg = request.WeightKg;
        product.ShortDescription = request.ShortDescription.Trim();
        product.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        product.ImageUrl = string.IsNullOrWhiteSpace(request.ImageUrl) ? null : request.ImageUrl.Trim();
        product.IsFeatured = request.IsFeatured;
        product.IsActive = request.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Products.RemoveSpecifications(product.Specifications.ToList());
        product.Specifications.Clear();

        int order = 0;
        foreach (ProductSpecificationDto spec in request.Specifications.Where(s => !string.IsNullOrWhiteSpace(s.Name) && !string.IsNullOrWhiteSpace(s.Value)))
        {
            product.Specifications.Add(new ProductSpecification
            {
                ProductId = product.Id,
                Name = spec.Name.Trim(),
                Value = spec.Value.Trim(),
                Unit = string.IsNullOrWhiteSpace(spec.Unit) ? null : spec.Unit.Trim(),
                DisplayOrder = spec.DisplayOrder > 0 ? spec.DisplayOrder : ++order
            });
        }

        await _unitOfWork.SaveChangesAsync(ct);

        Product? updated = await _unitOfWork.Products.GetByIdWithDetailsAsync(product.Id, ct);
        return ServiceResult<ProductDetailDto>.Ok(
            EntityMapper.ToDetailDto(updated ?? product),
            "محصول با موفقیت ویرایش شد.");
    }

    public async Task<ServiceResult<ProductSummaryDto>> UpdateInventoryAsync(int id, UpdateInventoryRequestDto request, CancellationToken ct = default)
    {
        Product? product = await _unitOfWork.Products.GetByIdForUpdateAsync(id, ct);
        if (product is null)
        {
            return ServiceResult<ProductSummaryDto>.NotFound("محصول مورد نظر یافت نشد.");
        }

        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        product.MinStockAlert = request.MinStockAlert;
        product.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(ct);

        Product? updated = await _unitOfWork.Products.GetByIdWithDetailsAsync(product.Id, ct);
        return ServiceResult<ProductSummaryDto>.Ok(
            EntityMapper.ToSummaryDto(updated ?? product),
            "قیمت و موجودی با موفقیت به‌روزرسانی شد.");
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        Product? product = await _unitOfWork.Products.GetByIdForUpdateAsync(id, ct);
        if (product is null)
        {
            return ServiceResult.NotFound("محصول مورد نظر یافت نشد.");
        }

        if (await _unitOfWork.Products.IsReferencedInOrdersAsync(id, ct))
        {
            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync(ct);
            return ServiceResult.Ok("به دلیل وجود این کالا در سوابق سفارش‌ها، به جای حذف فیزیکی غیرفعال شد.");
        }

        _unitOfWork.Products.Remove(product);
        await _unitOfWork.SaveChangesAsync(ct);

        return ServiceResult.Ok("محصول با موفقیت حذف شد.");
    }
}
