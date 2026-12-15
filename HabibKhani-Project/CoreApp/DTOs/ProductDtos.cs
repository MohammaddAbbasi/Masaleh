using System.ComponentModel.DataAnnotations;

namespace CoreApp.DTOs;

public class ProductSpecificationDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام مشخصه فنی الزامی است.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "مقدار مشخصه فنی الزامی است.")]
    [StringLength(200)]
    public string Value { get; set; } = string.Empty;

    [StringLength(40)]
    public string? Unit { get; set; }

    public int DisplayOrder { get; set; }
}

public class ProductSummaryDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int MinStockAlert { get; set; }
    public decimal? WeightKg { get; set; }
    public string ShortDescription { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ProductDetailDto : ProductSummaryDto
{
    public string? Description { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<ProductSpecificationDto> Specifications { get; set; } = new();
}

public class ProductQueryDto
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public string? Brand { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? InStockOnly { get; set; }
    public bool? FeaturedOnly { get; set; }
    public bool IncludeInactive { get; set; }
    public string SortBy { get; set; } = "newest";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

public class SaveProductRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "انتخاب دسته‌بندی الزامی است.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "کد کالا (SKU) الزامی است.")]
    [StringLength(50, MinimumLength = 2)]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام محصول الزامی است.")]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "برند یا تولیدکننده الزامی است.")]
    [StringLength(100, MinimumLength = 2)]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "واحد فروش الزامی است.")]
    [StringLength(60, MinimumLength = 1)]
    public string Unit { get; set; } = string.Empty;

    [Range(0, 100_000_000_000, ErrorMessage = "قیمت باید نامنفی باشد.")]
    public decimal Price { get; set; }

    [Range(0, 100_000_000, ErrorMessage = "موجودی باید نامنفی باشد.")]
    public int StockQuantity { get; set; }

    [Range(0, 100_000)]
    public int MinStockAlert { get; set; } = 10;

    [Range(0, 1_000_000)]
    public decimal? WeightKg { get; set; }

    [Required(ErrorMessage = "توضیح کوتاه الزامی است.")]
    [StringLength(400, MinimumLength = 4)]
    public string ShortDescription { get; set; } = string.Empty;

    public string? Description { get; set; }

    [StringLength(300)]
    public string? ImageUrl { get; set; }

    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;

    public List<ProductSpecificationDto> Specifications { get; set; } = new();
}

public class UpdateInventoryRequestDto
{
    [Range(0, 100_000_000_000, ErrorMessage = "قیمت باید نامنفی باشد.")]
    public decimal Price { get; set; }

    [Range(0, 100_000_000, ErrorMessage = "موجودی باید نامنفی باشد.")]
    public int StockQuantity { get; set; }

    [Range(0, 100_000)]
    public int MinStockAlert { get; set; } = 10;
}
