using Microsoft.AspNetCore.Mvc;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using BookBuddy.Api.Infrastructure;

namespace BookBuddy.Api.Controllers;

[ApiController]
[Route("api/friends")]
public class FriendsController : ControllerBase
{
    private readonly IFriendRepository _friends;
    private readonly IUserContext _userContext;
    private readonly IUserRepository _users;

    public FriendsController(IFriendRepository friends, IUserContext userContext, IUserRepository users)
    {
        _friends = friends;
        _userContext = userContext;
        _users = users;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponse>>> GetFriends()
    {
        var userId = _userContext.UserId;
        var friends = await _friends.GetFriendsAsync(userId);
        return Ok(friends);
    }

    [HttpPost]
    public async Task<IActionResult> AddFriend([FromBody] AddFriendRequest request)
    {
        var userId = _userContext.UserId;

        var friendId = await _users.GetByUsernameAsync(request.Username);
        if (friendId is null) return NotFound();

        var result = await _friends.AddFriendAsync(userId, friendId.Value);
        return result switch
        {
            AddFriendResult.Success       => Created($"/friends/{friendId}", null),
            AddFriendResult.Conflict      => Conflict(),
            AddFriendResult.InvalidTarget => BadRequest(),
            _                             => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> RemoveFriend(int id)
    {
        var userId = _userContext.UserId;
        var removed = await _friends.RemoveFriendAsync(userId, id);
        return removed ? NoContent() : NotFound();
    }
}
