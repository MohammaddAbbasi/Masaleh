using CoreApp.Common;
using CoreApp.DTOs;

namespace CoreApp.Interfaces.Services;

public interface IOrderService
{
    Task<ServiceResult<OrderDto>> CreateAsync(int userId, CreateOrderRequestDto request, CancellationToken ct = default);
    Task<ServiceResult<OrderDto>> GetByIdAsync(int orderId, int requesterUserId, bool isAdmin, CancellationToken ct = default);
    Task<List<OrderDto>> GetUserOrdersAsync(int userId, CancellationToken ct = default);
    Task<List<OrderDto>> GetAllOrdersAsync(string? status = null, CancellationToken ct = default);
    Task<ServiceResult<OrderDto>> UpdateStatusAsync(int orderId, UpdateOrderStatusRequestDto request, CancellationToken ct = default);
    Task<ServiceResult<OrderDto>> CancelByUserAsync(int orderId, int userId, CancellationToken ct = default);
}
