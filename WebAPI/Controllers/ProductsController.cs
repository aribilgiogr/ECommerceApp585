using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Product;
using Core.Concretes.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController(IProductService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponseDto>> GetById(Guid id)
    {
        var product = await service.GetByIdAsync(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpGet("category/{categoriId:guid}")]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetByCategoryId(Guid categoriId) =>
        Ok(await service.GetByCategoryIdAsync(categoriId));

    [HttpGet("brand/{brandId:guid}")]
    public async Task<ActionResult<IEnumerable<ProductResponseDto>>> GetByBrandId(Guid brandId) =>
        Ok(await service.GetByBrandIdAsync(brandId));

    [HttpGet("sku/{sku}")]
    public async Task<ActionResult<ProductResponseDto>> GetBySku(string sku)
    {
        var product = await service.GetBySKUAsync(sku);
        return product is null ? NotFound() : Ok(product);
    }

    [Authorize(Roles = nameof(UserRole.Admin)), HttpPost]
    public async Task<IActionResult> Create([FromBody] ProductCreateDto dto)
    {
        var reply = await service.CreateAsync(dto);
        return reply.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = reply.Data!.Id }, reply.Data)
            : BadRequest(reply);
    }

    [Authorize(Roles = nameof(UserRole.Admin)), HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] ProductUpdateDto dto)
    {
        if (id != dto.Id) return BadRequest("Id not match!");
        var reply = await service.UpdateAsync(dto);
        return reply.IsSuccess
            ? NoContent()
            : BadRequest(reply);
    }

    [Authorize(Roles = nameof(UserRole.Admin)), HttpDelete]
    public async Task<IActionResult> Delete(Guid id)
    {
        var reply = await service.DeleteAsync(id);
        return reply.IsSuccess
            ? NoContent()
            : BadRequest(reply);
    }

    [Authorize(Roles = nameof(UserRole.Admin)), HttpPatch("{id:guid}/stock")]
    public async Task<IActionResult> UpdateStock(Guid id, [FromBody] int quantityChange)
    {
        var reply = await service.UpdateStockAsync(id, quantityChange);
        return reply.IsSuccess
            ? NoContent()
            : BadRequest(reply);
    }
}