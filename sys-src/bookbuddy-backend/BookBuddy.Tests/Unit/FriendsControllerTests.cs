using BookBuddy.Api.Controllers;
using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace BookBuddy.Tests.Unit;

public class FriendsControllerTests
{
    private readonly IFriendRepository _friends = Substitute.For<IFriendRepository>();
    private readonly IUserContext _userContext = Substitute.For<IUserContext>();
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private FriendsController Controller() => new(_friends, _userContext, _users);

    // --- GetFriends ---

    [Fact]
    public async Task GetFriends_ReturnsFriendList()
    {
        _userContext.UserId.Returns(1);

        var list = new List<UserResponse> { new(2, "bob", null) };
        _friends.GetFriendsAsync(1).Returns(list);

        var result = await Controller().GetFriends();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Equal(list, ok.Value);
    }

    [Fact]
    public async Task GetFriends_NoFriends_ReturnsEmptyList()
    {
        _userContext.UserId.Returns(1);

        _friends.GetFriendsAsync(1).Returns(new List<UserResponse>());

        var result = await Controller().GetFriends();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Empty((IEnumerable<UserResponse>)ok.Value!);
    }

    // --- AddFriend ---

    [Fact]
    public async Task AddFriend_Success_ReturnsCreated()
    {
        _userContext.UserId.Returns(1);
        _users.GetByUsernameAsync("bob").Returns(2);
        _friends.AddFriendAsync(1, 2).Returns(AddFriendResult.Success);

        var result = await Controller().AddFriend(new AddFriendRequest("bob"));

        Assert.IsType<CreatedResult>(result);
    }

    [Fact]
    public async Task AddFriend_UserNotFound_ReturnsNotFound()
    {
        _userContext.UserId.Returns(1);
        _users.GetByUsernameAsync("nobody").Returns((int?)null);

        var result = await Controller().AddFriend(new AddFriendRequest("nobody"));

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task AddFriend_Conflict_ReturnsConflict()
    {
        _userContext.UserId.Returns(1);
        _users.GetByUsernameAsync("bob").Returns(2);
        _friends.AddFriendAsync(1, 2).Returns(AddFriendResult.Conflict);

        var result = await Controller().AddFriend(new AddFriendRequest("bob"));

        Assert.IsType<ConflictResult>(result);
    }

    [Fact]
    public async Task AddFriend_InvalidTarget_ReturnsBadRequest()
    {
        _userContext.UserId.Returns(1);
        _users.GetByUsernameAsync("alice").Returns(1); // same as caller
        _friends.AddFriendAsync(1, 1).Returns(AddFriendResult.InvalidTarget);

        var result = await Controller().AddFriend(new AddFriendRequest("alice"));

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task AddFriend_UnknownResult_Returns500()
    {
        _userContext.UserId.Returns(1);
        _users.GetByUsernameAsync("bob").Returns(2);
        _friends.AddFriendAsync(1, 2).Returns((AddFriendResult)99);

        var result = await Controller().AddFriend(new AddFriendRequest("bob"));

        Assert.IsType<StatusCodeResult>(result);
        Assert.Equal(500, ((StatusCodeResult)result).StatusCode);
    }

    // --- RemoveFriend ---

    [Fact]
    public async Task RemoveFriend_Found_ReturnsNoContent()
    {
        _userContext.UserId.Returns(1);
        _friends.RemoveFriendAsync(1, 2).Returns(true);

        var result = await Controller().RemoveFriend(2);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task RemoveFriend_NotFound_Returns404()
    {
        _userContext.UserId.Returns(1);
        _friends.RemoveFriendAsync(1, 99).Returns(false);

        var result = await Controller().RemoveFriend(99);

        Assert.IsType<NotFoundResult>(result);
    }
}
