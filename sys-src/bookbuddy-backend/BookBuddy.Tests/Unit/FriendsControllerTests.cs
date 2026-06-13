using BookBuddy.Api.Controllers;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace BookBuddy.Tests.Unit;

public class FriendsControllerTests
{
    private readonly IFriendRepository _friends = Substitute.For<IFriendRepository>();
    private FriendsController Controller() => new(_friends);

    // --- GetFriends ---

    [Fact]
    public async Task GetFriends_ReturnsFriendList()
    {
        var list = new List<FriendResponse> { new(2, "bob") };
        _friends.GetFriendsAsync(1).Returns(list);

        var result = await Controller().GetFriends(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(list, ok.Value);
    }

    [Fact]
    public async Task GetFriends_NoFriends_ReturnsEmptyList()
    {
        _friends.GetFriendsAsync(1).Returns(new List<FriendResponse>());

        var result = await Controller().GetFriends(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Empty((IEnumerable<FriendResponse>)ok.Value!);
    }

    // --- AddFriend ---

    [Fact]
    public async Task AddFriend_Success_ReturnsCreated()
    {
        _friends.AddFriendAsync(1, 2).Returns(AddFriendResult.Success);

        var result = await Controller().AddFriend(1, new AddFriendRequest(2));

        Assert.IsType<CreatedResult>(result);
    }

    [Fact]
    public async Task AddFriend_Conflict_ReturnsConflict()
    {
        _friends.AddFriendAsync(1, 2).Returns(AddFriendResult.Conflict);

        var result = await Controller().AddFriend(1, new AddFriendRequest(2));

        Assert.IsType<ConflictResult>(result);
    }

    [Fact]
    public async Task AddFriend_InvalidTarget_ReturnsBadRequest()
    {
        _friends.AddFriendAsync(1, 1).Returns(AddFriendResult.InvalidTarget);

        var result = await Controller().AddFriend(1, new AddFriendRequest(1));

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task AddFriend_UnknownResult_Returns500()
    {
        _friends.AddFriendAsync(1, 2).Returns((AddFriendResult)99);

        var result = await Controller().AddFriend(1, new AddFriendRequest(2));

        Assert.IsType<StatusCodeResult>(result);
        Assert.Equal(500, ((StatusCodeResult)result).StatusCode);
    }

    // --- RemoveFriend ---

    [Fact]
    public async Task RemoveFriend_Found_ReturnsNoContent()
    {
        _friends.RemoveFriendAsync(1, 2).Returns(true);

        var result = await Controller().RemoveFriend(1, 2);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task RemoveFriend_NotFound_Returns404()
    {
        _friends.RemoveFriendAsync(1, 99).Returns(false);

        var result = await Controller().RemoveFriend(1, 99);

        Assert.IsType<NotFoundResult>(result);
    }
}
