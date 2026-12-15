using System.ComponentModel.DataAnnotations;

namespace Front.Models;

public class ApiResult
{
    public bool Succeeded { get; init; }
    public string? Message { get; init; }
    public int StatusCode { get; init; }

    public static ApiResult Ok(string? message = null, int statusCode = 200) =>
        new() { Succeeded = true, Message = message, StatusCode = statusCode };

    public static ApiResult Fail(string message, int statusCode = 400) =>
        new() { Succeeded = false, Message = message, StatusCode = statusCode };
}

public class ApiResult<T> : ApiResult
{
    public T? Data { get; init; }

    public static ApiResult<T> Ok(T data, string? message = null, int statusCode = 200) =>
        new() { Succeeded = true, Data = data, Message = message, StatusCode = statusCode };

    public new static ApiResult<T> Fail(string message, int statusCode = 400) =>
        new() { Succeeded = false, Message = message, StatusCode = statusCode };
}

public class ApiMessageResponse
{
    public string? Message { get; set; }
    public string? Title { get; set; }
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);
}

public class RegisterRequest
{
    [Required(ErrorMessage = "نام و نام خانوادگی الزامی است.")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "نام باید حداقل ۲ کاراکتر باشد.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "ایمیل الزامی است.")]
    [EmailAddress(ErrorMessage = "فرمت ایمیل معتبر نیست.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "شماره تماس الزامی است.")]
    [StringLength(20, MinimumLength = 8, ErrorMessage = "شماره تماس معتبر نیست.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "رمز عبور الزامی است.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "رمز عبور باید حداقل ۶ کاراکتر باشد.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "تکرار رمز عبور الزامی است.")]
    [Compare(nameof(Password), ErrorMessage = "رمز عبور و تکرار آن یکسان نیستند.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginRequest
{
    [Required(ErrorMessage = "ایمیل الزامی است.")]
    [EmailAddress(ErrorMessage = "فرمت ایمیل معتبر نیست.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "رمز عبور الزامی است.")]
    public string Password { get; set; } = string.Empty;
}

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public UserProfile User { get; set; } = new();
}

public class UserProfile
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? DefaultAddress { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateProfileRequest
{
    [Required(ErrorMessage = "نام و نام خانوادگی الزامی است.")]
    [StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "شماره تماس الزامی است.")]
    [StringLength(20, MinimumLength = 8)]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(500)]
    public string? DefaultAddress { get; set; }
}

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "رمز عبور فعلی الزامی است.")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "رمز عبور جدید الزامی است.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "رمز عبور جدید باید حداقل ۶ کاراکتر باشد.")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "تکرار رمز عبور جدید الزامی است.")]
    [Compare(nameof(NewPassword), ErrorMessage = "رمز عبور جدید و تکرار آن یکسان نیستند.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}

public class CategoryModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string IconName { get; set; } = "box";
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public int ProductCount { get; set; }
}

public class SaveCategoryRequest
{
    [Required(ErrorMessage = "نام دسته‌بندی الزامی است.")]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "شناسه انگلیسی (Slug) الزامی است.")]
    [StringLength(120, MinimumLength = 2)]
    public string Slug { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public string IconName { get; set; } = "box";

    [Range(0, 1000)]
    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;
}

public class ProductSpecificationModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public int DisplayOrder { get; set; }
}

public class ProductSummaryModel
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

public class ProductDetailModel : ProductSummaryModel
{
    public string? Description { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<ProductSpecificationModel> Specifications { get; set; } = new();
}

public class ProductQuery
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

public class SaveProductRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "انتخاب دسته‌بندی الزامی است.")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "کد کالا (SKU) الزامی است.")]
    [StringLength(50, MinimumLength = 2)]
    public string Sku { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام محصول الزامی است.")]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "برند الزامی است.")]
    [StringLength(100, MinimumLength = 2)]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "واحد فروش الزامی است.")]
    [StringLength(60, MinimumLength = 1)]
    public string Unit { get; set; } = string.Empty;

    [Range(0, 100_000_000_000, ErrorMessage = "قیمت معتبر نیست.")]
    public decimal Price { get; set; }

    [Range(0, 100_000_000, ErrorMessage = "موجودی معتبر نیست.")]
    public int StockQuantity { get; set; }

    [Range(0, 100_000)]
    public int MinStockAlert { get; set; } = 10;

    [Range(0, 1_000_000)]
    public decimal? WeightKg { get; set; }

    [Required(ErrorMessage = "توضیح کوتاه الزامی است.")]
    [StringLength(400, MinimumLength = 4)]
    public string ShortDescription { get; set; } = string.Empty;

    public string? Description { get; set; }
    public string? ImageUrl { get; set; } = "images/products/placeholder.svg";
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public List<ProductSpecificationModel> Specifications { get; set; } = new();
}

public class UpdateInventoryRequest
{
    [Range(0, 100_000_000_000)]
    public decimal Price { get; set; }

    [Range(0, 100_000_000)]
    public int StockQuantity { get; set; }

    [Range(0, 100_000)]
    public int MinStockAlert { get; set; } = 10;
}

public class CartItemModel
{
    public int ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public int MaxStock { get; set; }
    public string? ImageUrl { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public class CreateOrderItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CreateOrderRequest
{
    [Required(ErrorMessage = "نام تحویل‌گیرنده الزامی است.")]
    [StringLength(150, MinimumLength = 2)]
    public string ReceiverName { get; set; } = string.Empty;

    [Required(ErrorMessage = "شماره تماس تحویل‌گیرنده الزامی است.")]
    [StringLength(20, MinimumLength = 8)]
    public string ReceiverPhone { get; set; } = string.Empty;

    [Required(ErrorMessage = "استان الزامی است.")]
    [StringLength(80, MinimumLength = 2)]
    public string Province { get; set; } = string.Empty;

    [Required(ErrorMessage = "شهر الزامی است.")]
    [StringLength(80, MinimumLength = 2)]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "آدرس تحویل الزامی است.")]
    [StringLength(500, MinimumLength = 5)]
    public string ShippingAddress { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PostalCode { get; set; }

    [Required]
    public string PaymentMethod { get; set; } = "CashOnDelivery";

    [StringLength(500)]
    public string? CustomerNote { get; set; }

    public List<CreateOrderItemRequest> Items { get; set; } = new();
}

public class OrderItemModel
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductSku { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

public class OrderModel
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string CustomerEmail { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal SubTotal { get; set; }
    public decimal ShippingCost { get; set; }
    public decimal TotalAmount { get; set; }
    public string ReceiverName { get; set; } = string.Empty;
    public string ReceiverPhone { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public string? CustomerNote { get; set; }
    public string? AdminNote { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<OrderItemModel> Items { get; set; } = new();
}

public class UpdateOrderStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? AdminNote { get; set; }
}

public class EstimationVariantModel
{
    public string VariantKey { get; set; } = string.Empty;
    public string VariantLabel { get; set; } = string.Empty;
    public decimal DefaultWastePercent { get; set; }
}

public class EstimationOperationModel
{
    public string OperationCode { get; set; } = string.Empty;
    public string OperationTitle { get; set; } = string.Empty;
    public string BaseInputUnit { get; set; } = "m2";
    public bool ScalesWithThickness { get; set; }
    public decimal? DefaultThicknessCm { get; set; }
    public decimal DefaultWastePercent { get; set; }
    public bool SupportsRebarOption { get; set; }
    public List<EstimationVariantModel> Variants { get; set; } = new();
}

public class EstimateRequest
{
    public string? ProjectTitle { get; set; }

    [Required(ErrorMessage = "نوع عملیات الزامی است.")]
    public string OperationCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "زیرنوع عملیات الزامی است.")]
    public string VariantKey { get; set; } = string.Empty;

    [Range(0.1, 1_000_000, ErrorMessage = "مقدار باید بزرگ‌تر از صفر باشد.")]
    public decimal AreaOrVolume { get; set; } = 25m;

    [Range(0.1, 1000, ErrorMessage = "ضخامت معتبر نیست.")]
    public decimal? ThicknessCm { get; set; }

    public bool CalculateVolumeFromArea { get; set; }

    [Range(0, 50, ErrorMessage = "درصد پرت باید بین ۰ تا ۵۰ باشد.")]
    public decimal? WastePercent { get; set; }

    public bool IncludeRebar { get; set; }
    public bool SaveToHistory { get; set; }
}

public class EstimatedMaterialItemModel
{
    public string MaterialName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal NetQuantity { get; set; }
    public decimal QuantityWithWaste { get; set; }
    public int RecommendedOrderQuantity { get; set; }
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public decimal? UnitPrice { get; set; }
    public int? AvailableStock { get; set; }
    public decimal? EstimatedCost { get; set; }
    public string? Notes { get; set; }
}

public class EstimateResponse
{
    public int? SavedRecordId { get; set; }
    public string ProjectTitle { get; set; } = string.Empty;
    public string OperationCode { get; set; } = string.Empty;
    public string OperationTitle { get; set; } = string.Empty;
    public string VariantLabel { get; set; } = string.Empty;
    public decimal InputQuantity { get; set; }
    public string InputUnit { get; set; } = "m2";
    public decimal EffectiveQuantity { get; set; }
    public decimal? ThicknessCm { get; set; }
    public decimal WastePercent { get; set; }
    public decimal EstimatedTotalCost { get; set; }
    public List<EstimatedMaterialItemModel> Materials { get; set; } = new();
    public string Disclaimer { get; set; } = string.Empty;
}

public class EstimationRecordModel
{
    public int Id { get; set; }
    public string ProjectTitle { get; set; } = string.Empty;
    public string OperationCode { get; set; } = string.Empty;
    public string OperationTitle { get; set; } = string.Empty;
    public string VariantLabel { get; set; } = string.Empty;
    public decimal AreaOrVolume { get; set; }
    public string InputUnit { get; set; } = "m2";
    public decimal? ThicknessCm { get; set; }
    public decimal WastePercent { get; set; }
    public decimal EstimatedTotalCost { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<EstimatedMaterialItemModel> Materials { get; set; } = new();
}

public class EstimationFormulaModel
{
    public int Id { get; set; }
    public string OperationCode { get; set; } = string.Empty;
    public string OperationTitle { get; set; } = string.Empty;
    public string VariantKey { get; set; } = string.Empty;
    public string VariantLabel { get; set; } = string.Empty;
    public string MaterialName { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal QuantityPerUnit { get; set; }
    public string BaseInputUnit { get; set; } = "m2";
    public bool ScalesWithThickness { get; set; }
    public decimal DefaultWastePercent { get; set; }
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateEstimationFormulaRequest
{
    [Required]
    public string MaterialName { get; set; } = string.Empty;

    [Required]
    public string Unit { get; set; } = string.Empty;

    [Range(0.0001, 100_000)]
    public decimal QuantityPerUnit { get; set; }

    [Range(0, 50)]
    public decimal DefaultWastePercent { get; set; }

    public int? ProductId { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CategoryStatModel
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public int TotalStock { get; set; }
}

public class DashboardSummaryModel
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int TotalProducts { get; set; }
    public int LowStockProductsCount { get; set; }
    public int OutOfStockProductsCount { get; set; }
    public int TotalUsers { get; set; }
    public int TotalEstimations { get; set; }
    public List<ProductSummaryModel> LowStockProducts { get; set; } = new();
    public List<OrderModel> RecentOrders { get; set; } = new();
    public List<CategoryStatModel> CategoryStats { get; set; } = new();
}

public class AdminUserModel
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int OrderCount { get; set; }
}

public class UpdateUserStatusRequest
{
    public bool IsActive { get; set; }
}
