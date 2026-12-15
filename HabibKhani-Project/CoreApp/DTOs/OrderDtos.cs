using System.ComponentModel.DataAnnotations;

namespace CoreApp.DTOs;

public class CreateOrderItemRequestDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 10_000_000, ErrorMessage = "تعداد باید حداقل ۱ باشد.")]
    public int Quantity { get; set; }
}

public class CreateOrderRequestDto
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

    [Required]
    [MinLength(1, ErrorMessage = "سبد خرید نمی‌تواند خالی باشد.")]
    public List<CreateOrderItemRequestDto> Items { get; set; } = new();
}

public class OrderItemDto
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

public class OrderDto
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
    public List<OrderItemDto> Items { get; set; } = new();
}

public class UpdateOrderStatusRequestDto
{
    [Required(ErrorMessage = "وضعیت سفارش الزامی است.")]
    public string Status { get; set; } = string.Empty;

    [StringLength(500)]
    public string? AdminNote { get; set; }
}
