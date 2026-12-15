using CoreApp.Entities;
using CoreApp.Enums;
using CoreApp.Interfaces.Repositories;
using Database.Context;
using Microsoft.EntityFrameworkCore;

namespace Database.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly MasalehDbContext _context;

    public OrderRepository(MasalehDbContext context)
    {
        _context = context;
    }

    public Task<Order?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
    {
        return _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, ct);
    }

    public Task<Order?> GetByIdForUpdateAsync(int id, CancellationToken ct = default)
    {
        return _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, ct);
    }

    public Task<List<Order>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return _context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.Id)
            .ToListAsync(ct);
    }

    public Task<List<Order>> GetAllAsync(OrderStatus? status, CancellationToken ct = default)
    {
        IQueryable<Order> query = _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items);

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        return query
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.Id)
            .ToListAsync(ct);
    }

    public Task<List<Order>> GetRecentAsync(int take, CancellationToken ct = default)
    {
        return _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt)
            .ThenByDescending(o => o.Id)
            .Take(take)
            .ToListAsync(ct);
    }

    public Task<int> CountAsync(OrderStatus? status = null, CancellationToken ct = default)
    {
        return status.HasValue
            ? _context.Orders.CountAsync(o => o.Status == status.Value, ct)
            : _context.Orders.CountAsync(ct);
    }

    public async Task<decimal> GetTotalRevenueAsync(CancellationToken ct = default)
    {
        return await _context.Orders
            .Where(o => o.Status != OrderStatus.Cancelled)
            .SumAsync(o => (decimal?)o.TotalAmount, ct) ?? 0m;
    }

    public async Task<int> GetNextSequenceAsync(CancellationToken ct = default)
    {
        int? maxId = await _context.Orders.MaxAsync(o => (int?)o.Id, ct);
        return (maxId ?? 0) + 1001;
    }

    public Task AddAsync(Order order, CancellationToken ct = default)
    {
        return _context.Orders.AddAsync(order, ct).AsTask();
    }
}
