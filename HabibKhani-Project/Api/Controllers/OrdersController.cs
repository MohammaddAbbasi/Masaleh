using Api.Extensions;
using CoreApp.Common;
using CoreApp.DTOs;
using CoreApp.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequestDto request, CancellationToken ct)
    {
        int? userId = User.GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        ServiceResult<OrderDto> result = await _orderService.CreateAsync(userId.Value, request, ct);
        return this.ToActionResult(result);
    }

    [HttpGet("my")]
    public async Task<ActionResult<List<OrderDto>>> GetMyOrders(CancellationToken ct)
    {
        int? userId = User.GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        List<OrderDto> orders = await _orderService.GetUserOrdersAsync(userId.Value, ct);
        return Ok(orders);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<OrderDto>>> GetAll([FromQuery] string? status = null, CancellationToken ct = default)
    {
        List<OrderDto> orders = await _orderService.GetAllOrdersAsync(status, ct);
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        int? userId = User.GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        ServiceResult<OrderDto> result = await _orderService.GetByIdAsync(id, userId.Value, User.IsAdmin(), ct);
        return this.ToActionResult(result);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequestDto request, CancellationToken ct)
    {
        ServiceResult<OrderDto> result = await _orderService.UpdateStatusAsync(id, request, ct);
        return this.ToActionResult(result);
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        int? userId = User.GetUserId();
        if (!userId.HasValue)
        {
            return Unauthorized();
        }

        ServiceResult<OrderDto> result = await _orderService.CancelByUserAsync(id, userId.Value, ct);
        return this.ToActionResult(result);
    }
}
