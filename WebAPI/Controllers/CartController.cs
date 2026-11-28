using System.Security.Claims;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Cart;
using Core.Concretes.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController(ICartService service) : ControllerBase
{
    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }


    [HttpGet]
    public ActionResult<CartResponseDto> GetMyCart()
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var cart = service.GetUserCartAsync(userId.Value);
        return Ok(cart);
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartResponseDto>> UpsertCartItem([FromBody] CartItemUpsertDto dto)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var updatedCart = await service.UpsertItemAsync(userId.Value, dto);
        return Ok(updatedCart);
    }

    [HttpDelete("items/{productId:guid}")]
    public async Task<ActionResult<CartResponseDto>> RemoveItem(Guid productId)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        var updatedCart = await service.RemoveItemAsync(userId.Value, productId);
        return Ok(updatedCart);
    }

    [HttpDelete]
    public async Task<IActionResult> ClearCart()
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        await service.ClearCartAsync(userId.Value);
        return NoContent();
    }
}

