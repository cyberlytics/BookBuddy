using Microsoft.AspNetCore.Mvc;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;

namespace BookBuddy.Api.Controllers;

[ApiController]
[Route("api/users/{userid:int}/friends")]
public class FriendsController : ControllerBase
{
    // NOTE: schema has no accept/pending state, so add-friend is an instant
    //       friendship for now (request/accept flow needs a schema change).

    private readonly IFriendRepository _friends;

    public FriendsController(IFriendRepository friends)
    {
        _friends = friends;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FriendResponse>>> GetFriends(int userid)
    {
        var friends = await _friends.GetFriendsAsync(userid);
        return Ok(friends);
    }

    [HttpPost]
    public async Task<IActionResult> AddFriend(int userid, [FromBody] AddFriendRequest request)
    {
        var result = await _friends.AddFriendAsync(userid, request.UserId);
        return result switch
        {
            AddFriendResult.Success       => Created($"/api/users/{userid}/friends/{request.UserId}", null),
            AddFriendResult.Conflict      => Conflict(),
            AddFriendResult.InvalidTarget => BadRequest(),
            _                             => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [HttpDelete("{friendid:int}")]
    public async Task<IActionResult> RemoveFriend(int userid, int friendid)
    {
        var removed = await _friends.RemoveFriendAsync(userid, friendid);
        return removed ? NoContent() : NotFound();
    }
}
