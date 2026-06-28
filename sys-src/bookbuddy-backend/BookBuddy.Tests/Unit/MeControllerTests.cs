using BookBuddy.Api.Controllers;
using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace BookBuddy.Tests.Unit;

public class MeControllerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IUserContext _userContext = Substitute.For<IUserContext>();
    private MeController Controller() => new(_users, _userContext);

    // --- Get ---

    [Fact]
    public async Task Get_Found_ReturnsUser()
    {
        _userContext.UserId.Returns(1);
        _users.GetByIdAsync(1).Returns(new UserResponse(1, "alice", "Alice"));

        var result = await Controller().Get();

        var user = Assert.IsType<UserResponse>(result.Value);
        Assert.Equal("alice", user.Username);
        Assert.Equal("Alice", user.DisplayName);
    }

    [Fact]
    public async Task Get_NotFound_Returns404()
    {
        _userContext.UserId.Returns(99);
        _users.GetByIdAsync(99).Returns((UserResponse?)null);

        var result = await Controller().Get();

        Assert.IsType<NotFoundResult>(result.Result);
    }

    // --- Patch ---

    [Fact]
    public async Task Patch_Password_ReturnsOk()
    {
        _userContext.UserId.Returns(1);
        _users.UpdatePasswordAsync(1, Arg.Any<byte[]>()).Returns(true);

        var result = await Controller().Patch(new UpdateMeRequest("newpass", null));

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task Patch_PasswordUserNotFound_Returns404()
    {
        _userContext.UserId.Returns(99);
        _users.UpdatePasswordAsync(99, Arg.Any<byte[]>()).Returns(false);

        var result = await Controller().Patch(new UpdateMeRequest("newpass", null));

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Patch_DisplayName_ReturnsOk()
    {
        _userContext.UserId.Returns(1);
        _users.UpdateDisplayNameAsync(1, "Alice Smith").Returns(true);

        var result = await Controller().Patch(new UpdateMeRequest(null, "Alice Smith"));

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task Patch_DisplayNameUserNotFound_Returns404()
    {
        _userContext.UserId.Returns(99);
        _users.UpdateDisplayNameAsync(99, "Alice").Returns(false);

        var result = await Controller().Patch(new UpdateMeRequest(null, "Alice"));

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Patch_Empty_ReturnsOkWithoutCalling()
    {
        _userContext.UserId.Returns(1);

        var result = await Controller().Patch(new UpdateMeRequest(null, null));

        Assert.IsType<OkResult>(result);
        await _users.DidNotReceive().UpdatePasswordAsync(Arg.Any<int>(), Arg.Any<byte[]>());
        await _users.DidNotReceive().UpdateDisplayNameAsync(Arg.Any<int>(), Arg.Any<string?>());
    }

    // --- Delete ---

    [Fact]
    public async Task Delete_Found_ReturnsNoContent()
    {
        _userContext.UserId.Returns(1);
        _users.SoftDeleteAsync(1).Returns(true);

        var result = await Controller().Delete();

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_NotFound_Returns404()
    {
        _userContext.UserId.Returns(99);
        _users.SoftDeleteAsync(99).Returns(false);

        var result = await Controller().Delete();

        Assert.IsType<NotFoundResult>(result);
    }
}
