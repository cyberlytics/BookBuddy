using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Repositories;

namespace BookBuddy.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly ISessionService _sessionService;
    private readonly IUserRepository _users;

    public AuthController(IConfiguration config, ISessionService sessionService, IUserRepository users)
    {
        _config = config;
        _sessionService = sessionService;
        _users = users;
    }

    public record LoginRequest(string Username, string Password);

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _users.GetForLoginAsync(request.Username);

        if (result is null)
            return Unauthorized();

        var (userId, hash) = result.Value;

        if (!PasswordHasher.Verify(request.Password, hash))
            return Unauthorized();

        var sessionId = await _sessionService.CreateAsync(userId);

        return Ok(new { token = sessionId, userId });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var raw = Request.Headers["Authorization"].ToString()
            .Replace("Bearer ", "")
            .Trim();

        if (!Guid.TryParse(raw, out var sessionId))
            return BadRequest();

        await _sessionService.LogoutAsync(sessionId);

        return NoContent();
    }

    public record RegisterRequest(string Username, string Password, string? DisplayName = null);

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var hash = PasswordHasher.Hash(request.Password);
        var userId = await _users.CreateAsync(request.Username, hash, request.DisplayName);

        if (userId is null)
            return Conflict(new { message = "Username already taken" });

        var sessionId = await _sessionService.CreateAsync(userId.Value);
        return Ok(new { token = sessionId, userId = userId.Value });
    }
}
