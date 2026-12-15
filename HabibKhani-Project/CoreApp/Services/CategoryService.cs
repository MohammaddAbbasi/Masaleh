using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Entities;
using CoreApp.Interfaces.Repositories;
using CoreApp.Interfaces.Services;

namespace CoreApp.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<List<CategoryDto>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        return _unitOfWork.Categories.GetAllWithCountsAsync(includeInactive, ct);
    }

    public async Task<ServiceResult<CategoryDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        List<CategoryDto> all = await _unitOfWork.Categories.GetAllWithCountsAsync(includeInactive: true, ct);
        CategoryDto? found = all.FirstOrDefault(c => c.Id == id);
        return found is null
            ? ServiceResult<CategoryDto>.NotFound("دسته‌بندی مورد نظر یافت نشد.")
            : ServiceResult<CategoryDto>.Ok(found);
    }

    public async Task<ServiceResult<CategoryDto>> CreateAsync(SaveCategoryRequestDto request, CancellationToken ct = default)
    {
        string name = request.Name.Trim();
        string slug = NormalizeSlug(request.Slug);

        if (string.IsNullOrEmpty(slug))
        {
            return ServiceResult<CategoryDto>.Fail("شناسه انگلیسی (Slug) معتبر نیست.");
        }

        if (await _unitOfWork.Categories.NameExistsAsync(name, null, ct))
        {
            return ServiceResult<CategoryDto>.Conflict("دسته‌بندی با این نام قبلاً ثبت شده است.");
        }

        if (await _unitOfWork.Categories.SlugExistsAsync(slug, null, ct))
        {
            return ServiceResult<CategoryDto>.Conflict("دسته‌بندی با این شناسه (Slug) قبلاً ثبت شده است.");
        }

        Category category = new()
        {
            Name = name,
            Slug = slug,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            IconName = string.IsNullOrWhiteSpace(request.IconName) ? "box" : request.IconName.Trim(),
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive
        };

        await _unitOfWork.Categories.AddAsync(category, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return ServiceResult<CategoryDto>.Ok(new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            IconName = category.IconName,
            DisplayOrder = category.DisplayOrder,
            IsActive = category.IsActive,
            ProductCount = 0
        }, "دسته‌بندی با موفقیت ایجاد شد.", 201);
    }

    public async Task<ServiceResult<CategoryDto>> UpdateAsync(int id, SaveCategoryRequestDto request, CancellationToken ct = default)
    {
        Category? category = await _unitOfWork.Categories.GetByIdAsync(id, ct);
        if (category is null)
        {
            return ServiceResult<CategoryDto>.NotFound("دسته‌بندی مورد نظر یافت نشد.");
        }

        string name = request.Name.Trim();
        string slug = NormalizeSlug(request.Slug);

        if (string.IsNullOrEmpty(slug))
        {
            return ServiceResult<CategoryDto>.Fail("شناسه انگلیسی (Slug) معتبر نیست.");
        }

        if (await _unitOfWork.Categories.NameExistsAsync(name, id, ct))
        {
            return ServiceResult<CategoryDto>.Conflict("دسته‌بندی دیگری با این نام وجود دارد.");
        }

        if (await _unitOfWork.Categories.SlugExistsAsync(slug, id, ct))
        {
            return ServiceResult<CategoryDto>.Conflict("دسته‌بندی دیگری با این شناسه (Slug) وجود دارد.");
        }

        category.Name = name;
        category.Slug = slug;
        category.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        category.IconName = string.IsNullOrWhiteSpace(request.IconName) ? "box" : request.IconName.Trim();
        category.DisplayOrder = request.DisplayOrder;
        category.IsActive = request.IsActive;

        await _unitOfWork.SaveChangesAsync(ct);

        ServiceResult<CategoryDto> updated = await GetByIdAsync(id, ct);
        return updated.Succeeded && updated.Data is not null
            ? ServiceResult<CategoryDto>.Ok(updated.Data, "دسته‌بندی با موفقیت ویرایش شد.")
            : updated;
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        Category? category = await _unitOfWork.Categories.GetByIdAsync(id, ct);
        if (category is null)
        {
            return ServiceResult.NotFound("دسته‌بندی مورد نظر یافت نشد.");
        }

        if (await _unitOfWork.Categories.HasProductsAsync(id, ct))
        {
            return ServiceResult.Conflict("این دسته‌بندی دارای محصول است و قابل حذف نیست. ابتدا محصولات آن را منتقل یا حذف کنید.");
        }

        _unitOfWork.Categories.Remove(category);
        await _unitOfWork.SaveChangesAsync(ct);

        return ServiceResult.Ok("دسته‌بندی با موفقیت حذف شد.");
    }

    private static string NormalizeSlug(string input)
    {
        string trimmed = input.Trim().ToLowerInvariant().Replace(' ', '-');
        char[] filtered = trimmed.Where(c => char.IsAsciiLetterOrDigit(c) || c == '-').ToArray();
        return new string(filtered).Trim('-');
    }
}
