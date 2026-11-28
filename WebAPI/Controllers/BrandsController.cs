using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Brand;
using Core.Concretes.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BrandsController(IBrandService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var brand = await service.GetByIdAsync(id);
        return brand is null ? NotFound() : Ok(brand);
    }

    [Authorize(Roles = nameof(UserRole.Admin)), HttpPost]
    public async Task<IActionResult> Create(BrandCreateDto dto)
    {
        var reply = await service.CreateAsync(dto);
        return reply.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = reply.Data!.Id }, reply.Data)
            : BadRequest();
    }

    [Authorize(Roles = nameof(UserRole.Admin)), HttpPut]
    public async Task<IActionResult> Update(BrandUpdateDto dto)
    {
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
}

