using System.Security.Claims;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Auth;
using Core.Concretes.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(IUserService service) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> GetMyProfile()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId)) return Unauthorized();

        var profile = await service.GetProfileAsync(userId);
        return profile != null ? Ok(profile) : NotFound();
    }

    [Authorize(Roles = nameof(UserRole.Admin)), HttpGet]
    public async Task<ActionResult<IEnumerable<UserProfileDto>>> GetAllUsers()
    {
        return Ok(await service.GetAllUsersAsync());
    }

    [Authorize(Roles = nameof(UserRole.Admin)), HttpPatch("{id:guid}/role")]
    public async Task<ActionResult> UpdateUserRole(Guid id, UserRole newRole)
    {
        var reply = await service.UpdateUserRoleAsync(id, newRole);
        return reply.IsSuccess ? NoContent() : BadRequest(reply);
    }

    [Authorize(Roles = nameof(UserRole.Admin)), HttpPatch("{id:guid}/deactivate")]
    public async Task<ActionResult> DeactivateUser(Guid id)
    {
        var reply = await service.DeactivateUserAsync(id);
        return reply.IsSuccess ? NoContent() : BadRequest(reply);
    }
}