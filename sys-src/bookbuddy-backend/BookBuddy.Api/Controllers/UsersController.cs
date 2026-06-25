using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookBuddy.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    // NOTE: no auth yet — {userid} routes will become "current user" once
    //       sessions exist, and ownership/visibility (403) checks come with it.

    private readonly IUserRepository _users;
    private readonly IUserContext _userContext;

    public UsersController(IUserRepository users, IUserContext userContext)
    {
        _users = users;
        _userContext = userContext;
    }

    // NOTE: Test method shows how to get the logged-in UserID
    [HttpGet]
    public int GetUserId() => _userContext.UserId;

    [AllowAnonymous]
    [HttpPost]
    public async Task<ActionResult<CreateUserResponse>> Create([FromBody] CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest();

        var hash = PasswordHasher.Hash(request.Password);
        var userId = await _users.CreateAsync(request.Username, hash);
        if (userId is null) return Conflict(); // username taken

        var response = new CreateUserResponse(userId.Value);
        return Created($"/api/users/{userId.Value}", response);
    }

    // Liefert Benutzerdaten anderer User, z.B. für künftige Freunde oder von Freunden
    // Brauchen wir evtl. nicht, wenn die benötigten Details von den andren Endpunkten übertragen werden
    [HttpGet("{userid:int}")]
    public async Task<ActionResult<UserResponse>> GetById(int userid)
    {
        var user = await _users.GetByIdAsync(userid);
        if (user is null) return NotFound();
        return user;
    }

    [HttpPatch]
    public async Task<IActionResult> Update([FromBody] UpdateUserRequest request)
    {
        var userId = _userContext.UserId;

        if (!string.IsNullOrWhiteSpace(request.Username))
        {
            var result = await _users.UpdateUsernameAsync(userId, request.Username);
            if (result is null) return Conflict(); // username taken
            if (result is false) return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            var hash = PasswordHasher.Hash(request.Password);
            var updated = await _users.UpdatePasswordAsync(userId, hash);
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
