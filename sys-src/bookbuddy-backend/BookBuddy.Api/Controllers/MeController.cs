using Microsoft.AspNetCore.Mvc;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using BookBuddy.Api.Infrastructure;

namespace BookBuddy.Api.Controllers;

[ApiController]
[Route("api/me")]
public class MeController : ControllerBase
{
    private readonly IUserRepository _users;
    private readonly IUserContext _userContext;

    public MeController(IUserRepository users, IUserContext userContext)
    {
        _users = users;
        _userContext = userContext;
    }

    [HttpGet]
    public async Task<ActionResult<UserResponse>> Get()
    {
        var userId = _userContext.UserId;
        var user = await _users.GetByIdAsync(userId);
        if (user is null) return NotFound();
        return user;
    }

    [HttpPatch]
    public async Task<IActionResult> Patch([FromBody] UpdateMeRequest request)
    {
        var userId = _userContext.UserId;

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            var hash = PasswordHasher.Hash(request.Password);
            var updated = await _users.UpdatePasswordAsync(userId, hash);
            if (!updated) return NotFound();
        }

        if (request.DisplayName is not null)
        {
            var updated = await _users.UpdateDisplayNameAsync(userId, request.DisplayName);
            if (!updated) return NotFound();
        }

        return Ok();
    }

    [HttpDelete]
    public async Task<IActionResult> Delete()
    {
        var userId = _userContext.UserId;
        var deleted = await _users.SoftDeleteAsync(userId);
        return deleted ? NoContent() : NotFound();
    }
}
