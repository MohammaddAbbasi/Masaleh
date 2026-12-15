using CoreApp.DTOs;
using CoreApp.Entities;

namespace CoreApp.Services;

internal static class EntityMapper
{
    public static UserProfileDto ToProfileDto(User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Email = user.Email,
        PhoneNumber = user.PhoneNumber,
        Role = user.Role.ToString(),
        DefaultAddress = user.DefaultAddress,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt
    };

    public static ProductSummaryDto ToSummaryDto(Product product) => new()
    {
        Id = product.Id,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name ?? string.Empty,
        Sku = product.Sku,
        Name = product.Name,
        Brand = product.Brand,
        Unit = product.Unit,
        Price = product.Price,
        StockQuantity = product.StockQuantity,
        MinStockAlert = product.MinStockAlert,
        WeightKg = product.WeightKg,
        ShortDescription = product.ShortDescription,
        ImageUrl = product.ImageUrl,
        IsFeatured = product.IsFeatured,
        IsActive = product.IsActive,
        CreatedAt = product.CreatedAt
    };

    public static ProductDetailDto ToDetailDto(Product product) => new()
    {
        Id = product.Id,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name ?? string.Empty,
        Sku = product.Sku,
        Name = product.Name,
        Brand = product.Brand,
        Unit = product.Unit,
        Price = product.Price,
        StockQuantity = product.StockQuantity,
        MinStockAlert = product.MinStockAlert,
        WeightKg = product.WeightKg,
        ShortDescription = product.ShortDescription,
        Description = product.Description,
        ImageUrl = product.ImageUrl,
        IsFeatured = product.IsFeatured,
        IsActive = product.IsActive,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt,
        Specifications = product.Specifications
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.Id)
            .Select(s => new ProductSpecificationDto
            {
                Id = s.Id,
                Name = s.Name,
                Value = s.Value,
                Unit = s.Unit,
                DisplayOrder = s.DisplayOrder
            })
            .ToList()
    };

    public static OrderDto ToOrderDto(Order order) => new()
    {
        Id = order.Id,
        OrderNumber = order.OrderNumber,
        UserId = order.UserId,
        CustomerEmail = order.User?.Email ?? string.Empty,
        CustomerName = order.User?.FullName ?? order.ReceiverName,
        Status = order.Status.ToString(),
        PaymentMethod = order.PaymentMethod.ToString(),
        SubTotal = order.SubTotal,
        ShippingCost = order.ShippingCost,
        TotalAmount = order.TotalAmount,
        ReceiverName = order.ReceiverName,
        ReceiverPhone = order.ReceiverPhone,
        Province = order.Province,
        City = order.City,
        ShippingAddress = order.ShippingAddress,
        PostalCode = order.PostalCode,
        CustomerNote = order.CustomerNote,
        AdminNote = order.AdminNote,
        CreatedAt = order.CreatedAt,
        UpdatedAt = order.UpdatedAt,
        Items = order.Items
            .OrderBy(i => i.Id)
            .Select(i => new OrderItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                ProductSku = i.ProductSku,
                Unit = i.Unit,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                LineTotal = i.LineTotal
            })
            .ToList()
    };

    public static EstimationFormulaDto ToFormulaDto(EstimationFormula formula) => new()
    {
        Id = formula.Id,
        OperationCode = formula.OperationCode,
        OperationTitle = formula.OperationTitle,
        VariantKey = formula.VariantKey,
        VariantLabel = formula.VariantLabel,
        MaterialName = formula.MaterialName,
        Unit = formula.Unit,
        QuantityPerUnit = formula.QuantityPerUnit,
        BaseInputUnit = formula.BaseInputUnit,
        ScalesWithThickness = formula.ScalesWithThickness,
        DefaultWastePercent = formula.DefaultWastePercent,
        ProductId = formula.ProductId,
        ProductName = formula.Product?.Name,
        Notes = formula.Notes,
        IsActive = formula.IsActive
    };
}
