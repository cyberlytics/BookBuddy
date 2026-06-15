using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BookBuddy.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    // NOTE: no auth yet — {userid} routes will become "current user" once
    //       sessions exist, and ownership/visibility (403) checks come with it.

    private readonly IUserRepository _users;
    private readonly IBookRepository _books;

    public UsersController(IUserRepository users, IBookRepository books)
    {
        _users = users;
        _books = books;
    }

    // NOTE: Test method shows how to get the logged-in UserID
    [HttpGet]
    public ActionResult<int> GetUserId()
    {
        var userId = User.GetUserId();
        return userId;
    }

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

    [HttpGet("{userid:int}")]
    public async Task<ActionResult<UserResponse>> GetById(int userid)
    {
        var user = await _users.GetByIdAsync(userid);
        if (user is null) return NotFound();
        return user;
    }

    [HttpPatch("{userid:int}")]
    public async Task<IActionResult> Update(int userid, [FromBody] UpdateUserRequest request)
    {
        // Only password is updatable for now (no DisplayName column in schema).
        if (string.IsNullOrWhiteSpace(request.Password)) return Ok();

        var hash = PasswordHasher.Hash(request.Password);
        var updated = await _users.UpdatePasswordAsync(userid, hash);
        return updated ? Ok() : NotFound();
    }

    [HttpDelete("{userid:int}")]
    public async Task<IActionResult> Delete(int userid)
    {
        var deleted = await _users.SoftDeleteAsync(userid);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("{userid:int}/library")]
    public async Task<IEnumerable<LibraryBookDto>> GetLibrary(int userid)
    {
        return await _books.GetLibraryAsync(userid);
    }
}
