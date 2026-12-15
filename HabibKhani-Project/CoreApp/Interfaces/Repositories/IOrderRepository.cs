using CoreApp.Entities;
using CoreApp.Enums;

namespace CoreApp.Interfaces.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<Order?> GetByIdForUpdateAsync(int id, CancellationToken ct = default);
    Task<List<Order>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<List<Order>> GetAllAsync(OrderStatus? status, CancellationToken ct = default);
    Task<List<Order>> GetRecentAsync(int take, CancellationToken ct = default);
    Task<int> CountAsync(OrderStatus? status = null, CancellationToken ct = default);
    Task<decimal> GetTotalRevenueAsync(CancellationToken ct = default);
    Task<int> GetNextSequenceAsync(CancellationToken ct = default);
    Task AddAsync(Order order, CancellationToken ct = default);
}
