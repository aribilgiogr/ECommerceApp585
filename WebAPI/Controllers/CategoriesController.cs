using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Category;
using Core.Concretes.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryResponseDto>>> GetAll()
    {
        return Ok(await service.GetAllAsync());
    }

    [HttpGet("tree")]
    public async Task<ActionResult<IEnumerable<CategoryResponseDto>>> GetTree()
    {
        return Ok(await service.GetCategoryTreeAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CategoryResponseDto>> GetById(Guid id)
    {
        var category = await service.GetByIdAsync(id);
        return category != null ? Ok(category) : NotFound();
    }

    [Authorize(Roles = nameof(UserRole.Admin)), HttpPost]
    public async Task<IActionResult> Create([FromBody] CategoryCreateDto dto)
    {
        var reply = await service.CreateAsync(dto);
        if (!reply.IsSuccess) return BadRequest(reply);
        return CreatedAtAction(nameof(GetById), new { id = reply.Data!.Id }, reply.Data);
    }

    [Authorize(Roles = nameof(UserRole.Admin)), HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CategoryUpdateDto dto)
    {
        if (id != dto.Id) return BadRequest("Id not match!");
        var reply = await service.UpdateAsync(dto);
        if (!reply.IsSuccess) return BadRequest(reply);
        return NoContent();
    }

    [Authorize(Roles = nameof(UserRole.Admin)), HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var reply = await service.DeleteAsync(id);
        if (!reply.IsSuccess) return Problem(string.Join(", ", reply.Errors!));
        return NoContent();
    }
}