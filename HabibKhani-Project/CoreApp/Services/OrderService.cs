using System.Globalization;
using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Entities;
using CoreApp.Enums;
using CoreApp.Interfaces.Repositories;
using CoreApp.Interfaces.Services;

namespace CoreApp.Services;

public class OrderService : IOrderService
{
    public const decimal FreeShippingThreshold = 20_000_000m;
    public const decimal StandardShippingCost = 450_000m;

    private readonly IUnitOfWork _unitOfWork;

    public OrderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<OrderDto>> CreateAsync(int userId, CreateOrderRequestDto request, CancellationToken ct = default)
    {
        if (request.Items.Count == 0)
        {
            return ServiceResult<OrderDto>.Fail("سبد خرید خالی است.");
        }

        if (!Enum.TryParse<PaymentMethod>(request.PaymentMethod, ignoreCase: true, out PaymentMethod paymentMethod))
        {
            return ServiceResult<OrderDto>.Fail("روش پرداخت انتخاب‌شده معتبر نیست.");
        }

        // Aggregate duplicate product lines defensively
        Dictionary<int, int> groupedItems = request.Items
            .GroupBy(i => i.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));

        if (groupedItems.Values.Any(qty => qty <= 0))
        {
            return ServiceResult<OrderDto>.Fail("تعداد هر کالا باید حداقل ۱ باشد.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            User? user = await _unitOfWork.Users.GetByIdAsync(userId, token);
            if (user is null || !user.IsActive)
            {
                return ServiceResult<OrderDto>.Forbidden("حساب کاربری معتبر یا فعال نیست.");
            }

            List<Product> products = await _unitOfWork.Products.GetByIdsForUpdateAsync(groupedItems.Keys, token);
            Dictionary<int, Product> productMap = products.ToDictionary(p => p.Id);

            DateTime now = DateTime.UtcNow;
            PersianCalendar pc = new();
            int persianYear = pc.GetYear(now);
            int seq = await _unitOfWork.Orders.GetNextSequenceAsync(token);

            Order order = new()
            {
                OrderNumber = $"MSL-{persianYear}-{seq:D4}",
                UserId = userId,
                Status = OrderStatus.Pending,
                PaymentMethod = paymentMethod,
                ReceiverName = request.ReceiverName.Trim(),
                ReceiverPhone = request.ReceiverPhone.Trim(),
                Province = request.Province.Trim(),
                City = request.City.Trim(),
                ShippingAddress = request.ShippingAddress.Trim(),
                PostalCode = string.IsNullOrWhiteSpace(request.PostalCode) ? null : request.PostalCode.Trim(),
                CustomerNote = string.IsNullOrWhiteSpace(request.CustomerNote) ? null : request.CustomerNote.Trim(),
                CreatedAt = now,
                UpdatedAt = now
            };

            decimal subTotal = 0m;

            foreach (KeyValuePair<int, int> entry in groupedItems)
            {
                if (!productMap.TryGetValue(entry.Key, out Product? product) || !product.IsActive)
                {
                    return ServiceResult<OrderDto>.Fail($"محصول با شناسه {entry.Key} موجود یا فعال نیست.");
                }

                if (product.StockQuantity < entry.Value)
                {
                    return ServiceResult<OrderDto>.Fail(
                        $"موجودی کالای «{product.Name}» کافی نیست (موجودی فعلی: {product.StockQuantity} {product.Unit}).");
                }

                decimal lineTotal = product.Price * entry.Value;
                subTotal += lineTotal;

                product.StockQuantity -= entry.Value;
                product.UpdatedAt = now;

                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductSku = product.Sku,
                    Unit = product.Unit,
                    UnitPrice = product.Price,
                    Quantity = entry.Value,
                    LineTotal = lineTotal
                });
            }

            order.SubTotal = subTotal;
            order.ShippingCost = subTotal >= FreeShippingThreshold ? 0m : StandardShippingCost;
            order.TotalAmount = order.SubTotal + order.ShippingCost;

            await _unitOfWork.Orders.AddAsync(order, token);
            await _unitOfWork.SaveChangesAsync(token);

            Order? saved = await _unitOfWork.Orders.GetByIdWithDetailsAsync(order.Id, token);
            return ServiceResult<OrderDto>.Ok(
                EntityMapper.ToOrderDto(saved ?? order),
                "سفارش شما با موفقیت ثبت شد.",
                201);
        }, result => result.Succeeded, ct);
    }

    public async Task<ServiceResult<OrderDto>> GetByIdAsync(int orderId, int requesterUserId, bool isAdmin, CancellationToken ct = default)
    {
        Order? order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(orderId, ct);
        if (order is null)
        {
            return ServiceResult<OrderDto>.NotFound("سفارش مورد نظر یافت نشد.");
        }

        if (!isAdmin && order.UserId != requesterUserId)
        {
            return ServiceResult<OrderDto>.Forbidden("شما اجازه مشاهده این سفارش را ندارید.");
        }

        return ServiceResult<OrderDto>.Ok(EntityMapper.ToOrderDto(order));
    }

    public async Task<List<OrderDto>> GetUserOrdersAsync(int userId, CancellationToken ct = default)
    {
        List<Order> orders = await _unitOfWork.Orders.GetByUserIdAsync(userId, ct);
        return orders.Select(EntityMapper.ToOrderDto).ToList();
    }

    public async Task<List<OrderDto>> GetAllOrdersAsync(string? status = null, CancellationToken ct = default)
    {
        OrderStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<OrderStatus>(status, ignoreCase: true, out OrderStatus value))
        {
            parsedStatus = value;
        }

        List<Order> orders = await _unitOfWork.Orders.GetAllAsync(parsedStatus, ct);
        return orders.Select(EntityMapper.ToOrderDto).ToList();
    }

    public async Task<ServiceResult<OrderDto>> UpdateStatusAsync(int orderId, UpdateOrderStatusRequestDto request, CancellationToken ct = default)
    {
        if (!Enum.TryParse<OrderStatus>(request.Status, ignoreCase: true, out OrderStatus newStatus))
        {
            return ServiceResult<OrderDto>.Fail("وضعیت سفارش نامعتبر است.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            Order? order = await _unitOfWork.Orders.GetByIdForUpdateAsync(orderId, token);
            if (order is null)
            {
                return ServiceResult<OrderDto>.NotFound("سفارش مورد نظر یافت نشد.");
            }

            OrderStatus previousStatus = order.Status;

            if (previousStatus == OrderStatus.Cancelled && newStatus != OrderStatus.Cancelled)
            {
                return ServiceResult<OrderDto>.Fail("سفارش لغوشده قابل بازگردانی نیست.");
            }

            if (previousStatus == OrderStatus.Delivered && newStatus == OrderStatus.Cancelled)
            {
                return ServiceResult<OrderDto>.Fail("سفارش تحویل‌شده قابل لغو نیست.");
            }

            DateTime now = DateTime.UtcNow;

            if (previousStatus != OrderStatus.Cancelled && newStatus == OrderStatus.Cancelled)
            {
                await RestoreStockAsync(order, now, token);
            }

            order.Status = newStatus;
            order.AdminNote = string.IsNullOrWhiteSpace(request.AdminNote) ? order.AdminNote : request.AdminNote.Trim();
            order.UpdatedAt = now;

            await _unitOfWork.SaveChangesAsync(token);

            Order? updated = await _unitOfWork.Orders.GetByIdWithDetailsAsync(order.Id, token);
            return ServiceResult<OrderDto>.Ok(
                EntityMapper.ToOrderDto(updated ?? order),
                "وضعیت سفارش با موفقیت به‌روزرسانی شد.");
        }, result => result.Succeeded, ct);
    }

    public async Task<ServiceResult<OrderDto>> CancelByUserAsync(int orderId, int userId, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            Order? order = await _unitOfWork.Orders.GetByIdForUpdateAsync(orderId, token);
            if (order is null)
            {
                return ServiceResult<OrderDto>.NotFound("سفارش مورد نظر یافت نشد.");
            }

            if (order.UserId != userId)
            {
                return ServiceResult<OrderDto>.Forbidden("شما اجازه لغو این سفارش را ندارید.");
            }

            if (order.Status != OrderStatus.Pending)
            {
                return ServiceResult<OrderDto>.Fail("تنها سفارش‌های در وضعیت «در انتظار بررسی» توسط کاربر قابل لغو هستند.");
            }

            DateTime now = DateTime.UtcNow;
            await RestoreStockAsync(order, now, token);

            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = now;

            await _unitOfWork.SaveChangesAsync(token);

            Order? updated = await _unitOfWork.Orders.GetByIdWithDetailsAsync(order.Id, token);
            return ServiceResult<OrderDto>.Ok(
                EntityMapper.ToOrderDto(updated ?? order),
                "سفارش شما لغو شد و موجودی کالاها به انبار بازگشت.");
        }, result => result.Succeeded, ct);
    }

    private async Task RestoreStockAsync(Order order, DateTime now, CancellationToken ct)
    {
        List<int> productIds = order.Items.Select(i => i.ProductId).Distinct().ToList();
        List<Product> products = await _unitOfWork.Products.GetByIdsForUpdateAsync(productIds, ct);
        Dictionary<int, Product> map = products.ToDictionary(p => p.Id);

        foreach (OrderItem item in order.Items)
        {
            if (map.TryGetValue(item.ProductId, out Product? product))
            {
                product.StockQuantity += item.Quantity;
                product.UpdatedAt = now;
            }
        }
    }
}
