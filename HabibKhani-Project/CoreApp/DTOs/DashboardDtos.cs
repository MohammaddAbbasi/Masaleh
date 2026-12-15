namespace CoreApp.DTOs;

public class CategoryStatDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public int TotalStock { get; set; }
}

public class DashboardSummaryDto
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int TotalProducts { get; set; }
    public int LowStockProductsCount { get; set; }
    public int OutOfStockProductsCount { get; set; }
    public int TotalUsers { get; set; }
    public int TotalEstimations { get; set; }
    public List<ProductSummaryDto> LowStockProducts { get; set; } = new();
    public List<OrderDto> RecentOrders { get; set; } = new();
    public List<CategoryStatDto> CategoryStats { get; set; } = new();
}
