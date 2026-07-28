using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SP2026.Business.Models;
using SP2026.Business.Services.Interfaces;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SP2026.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseModel>> Register(RegisterRequestModel request)
    {
        var result = await _authService.Register(request);
        if (result == null)
        {
            return Conflict("Email already exists.");
        }

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseModel>> Login(LoginRequestModel request)
    {
        var result = await _authService.Login(request);
        if (result == null)
        {
            return Unauthorized("Invalid email or password.");
        }

        return Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponseModel>> Refresh()
    {
        var result = await _authService.Refresh();
        if (result == null)
        {
            return Unauthorized("Invalid or expired refresh token.");
        }

        return Ok(result);
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        _authService.Logout(userId);
        return NoContent();
    }
}