using Microsoft.AspNetCore.Mvc;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using BookBuddy.Api.Infrastructure;

namespace BookBuddy.Api.Controllers;

[ApiController]
[Route("api/friends")]
public class FriendsController : ControllerBase
{
    // NOTE: schema has no accept/pending state, so add-friend is an instant
    //       friendship for now (request/accept flow needs a schema change).

    private readonly IFriendRepository _friends;
    private readonly IUserContext _userContext;

    public FriendsController(IFriendRepository friends, IUserContext userContext)
    {
        _friends = friends;
        _userContext = userContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FriendResponse>>> GetFriends()
    {
        var userId = _userContext.UserId;
        var friends = await _friends.GetFriendsAsync(userId);
        return Ok(friends);
    }

    [HttpPost]
    public async Task<IActionResult> AddFriend([FromBody] AddFriendRequest request)
    {
        var userId = _userContext.UserId;
        var result = await _friends.AddFriendAsync(userId, request.UserId);
        return result switch
        {
            AddFriendResult.Success       => Created($"/friends/{request.UserId}", null),
            AddFriendResult.Conflict      => Conflict(),
            AddFriendResult.InvalidTarget => BadRequest(),
            _                             => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [HttpDelete("{friendid:int}")]
    public async Task<IActionResult> RemoveFriend(int friendid)
    {
        var userId = _userContext.UserId;
        var removed = await _friends.RemoveFriendAsync(userId, friendid);
        return removed ? NoContent() : NotFound();
    }
}
