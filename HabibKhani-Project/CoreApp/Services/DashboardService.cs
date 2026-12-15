using CoreApp.DTOs;
using CoreApp.Entities;
using CoreApp.Enums;
using CoreApp.Interfaces.Repositories;
using CoreApp.Interfaces.Services;

namespace CoreApp.Services;

public class DashboardService : IDashboardService
{
    private readonly IUnitOfWork _unitOfWork;

    public DashboardService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        decimal totalRevenue = await _unitOfWork.Orders.GetTotalRevenueAsync(ct);
        int totalOrders = await _unitOfWork.Orders.CountAsync(null, ct);
        int pendingOrders = await _unitOfWork.Orders.CountAsync(OrderStatus.Pending, ct);
        int totalProducts = await _unitOfWork.Products.CountActiveAsync(ct);
        int lowStockCount = await _unitOfWork.Products.CountLowStockAsync(ct);
        int outOfStockCount = await _unitOfWork.Products.CountOutOfStockAsync(ct);
        int totalUsers = await _unitOfWork.Users.CountAsync(ct);
        int totalEstimations = await _unitOfWork.Estimations.CountRecordsAsync(ct);
        List<Product> lowStockProducts = await _unitOfWork.Products.GetLowStockProductsAsync(8, ct);
        List<Order> recentOrders = await _unitOfWork.Orders.GetRecentAsync(8, ct);
        List<CategoryStatDto> categoryStats = await _unitOfWork.Categories.GetStatsAsync(ct);

        return new DashboardSummaryDto
        {
            TotalRevenue = totalRevenue,
            TotalOrders = totalOrders,
            PendingOrders = pendingOrders,
            TotalProducts = totalProducts,
            LowStockProductsCount = lowStockCount,
            OutOfStockProductsCount = outOfStockCount,
            TotalUsers = totalUsers,
            TotalEstimations = totalEstimations,
            LowStockProducts = lowStockProducts.Select(EntityMapper.ToSummaryDto).ToList(),
            RecentOrders = recentOrders.Select(EntityMapper.ToOrderDto).ToList(),
            CategoryStats = categoryStats
        };
    }
}
