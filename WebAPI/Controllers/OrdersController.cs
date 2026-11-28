using System.Security.Claims;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Order;
using Core.Concretes.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(IOrderService service) : ControllerBase
{
    private Guid? GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        return claim != null && Guid.TryParse(claim.Value, out var id) ? id : Guid.Empty;
    }

    private bool IsAdmin() => User.IsInRole(nameof(UserRole.Admin));

    [HttpPost]
    public async Task<ActionResult<OrderResponseDto>> CreateFromCart([FromBody] OrderCreateDto dto)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var order = await service.CreateOrderAsync(userId.Value, dto);
        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpGet("my-orders")]
    public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetMyOrders()
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var orders = await service.GetUserOrdersAsync(userId.Value);
        return Ok(orders);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderResponseDto>> GetById(Guid id)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var order = await service.GetByIdAsync(id);
        if (order == null) return NotFound();

        if (order.UserId != userId.Value && !IsAdmin()) return Forbid();

        return Ok(order);
    }

    [HttpGet("number/{orderNumber}")]
    public async Task<ActionResult<OrderResponseDto>> GetByOrderNumber(string orderNumber)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var order = await service.GetByOrderNumberAsync(orderNumber);
        if (order == null) return NotFound();

        if (order.UserId != userId.Value && !IsAdmin()) return Forbid();

        return Ok(order);
    }

    [HttpGet, Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<ActionResult<IEnumerable<OrderResponseDto>>> GetAllOrders() =>
        Ok(await service.GetAllOrdersAsync());

    [HttpPatch("{id:guid}/status"), Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] OrderStatus status)
    {
        var reply = await service.UpdateOrderStatusAsync(id, status);
        return reply.IsSuccess ? NoContent() : BadRequest(reply);
    }
}

