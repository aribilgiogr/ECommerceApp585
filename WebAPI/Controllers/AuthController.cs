using System.Security.Claims;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Utilities._585.Models;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<Reply<TokenResponseDto>>> Register([FromBody] RegisterDto dto)
    {
        return Ok(await auth.RegisterAsync(dto));
    }

    [HttpPost("login")]
    public async Task<ActionResult<Reply<TokenResponseDto>>> Login([FromBody] LoginDto dto)
    {
        return Ok(await auth.LoginAsync(dto));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<Reply<TokenResponseDto>>> RefreshToken([FromBody] RefreshTokenDto dto)
    {
        return Ok(await auth.RefreshTokenAsync(dto));
    }

    [Authorize, HttpPost("revoke")]
    public async Task<ActionResult<Reply>> RevokeToken()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();
        return Ok(await auth.RevokeTokenAsync(userId));
    }
}