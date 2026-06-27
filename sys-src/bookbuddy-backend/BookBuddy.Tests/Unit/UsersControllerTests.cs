using BookBuddy.Api.Controllers;
using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace BookBuddy.Tests.Unit;

public class UsersControllerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IUserContext _userContext = Substitute.For<IUserContext>();
    private UsersController Controller() => new(_users, _userContext);

    // --- Create ---

    [Fact]
    public async Task Create_EmptyUsername_ReturnsBadRequest()
    {
        var result = await Controller().Create(new CreateUserRequest("", "pass"));
        Assert.IsType<BadRequestResult>(result.Result);
    }

    [Fact]
    public async Task Create_EmptyPassword_ReturnsBadRequest()
    {
        var result = await Controller().Create(new CreateUserRequest("user", ""));
        Assert.IsType<BadRequestResult>(result.Result);
    }

    [Fact]
    public async Task Create_Valid_ReturnsCreated()
    {
        _users.CreateAsync(Arg.Any<string>(), Arg.Any<byte[]>()).Returns(7);

        var result = await Controller().Create(new CreateUserRequest("alice", "pass123"));

        var created = Assert.IsType<CreatedResult>(result.Result);
        Assert.Equal("/api/users/7", created.Location);
    }

    [Fact]
    public async Task Create_DuplicateUsername_ReturnsConflict()
    {
        _users.CreateAsync(Arg.Any<string>(), Arg.Any<byte[]>()).Returns((int?)null);

        var result = await Controller().Create(new CreateUserRequest("alice", "pass"));

        Assert.IsType<ConflictResult>(result.Result);
    }

    // --- GetById ---

    [Fact]
    public async Task GetById_Found_ReturnsUser()
    {
        _users.GetByIdAsync(1).Returns(new UserResponse(1, "alice"));

        var result = await Controller().GetById(1);

        Assert.Equal("alice", result.Value?.Username);
    }

    [Fact]
    public async Task GetById_NotFound_Returns404()
    {
        _users.GetByIdAsync(99).Returns((UserResponse?)null);

        var result = await Controller().GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    // --- Update ---

    [Fact]
    public async Task Update_EmptyFields_ReturnsOkWithoutCalling()
    {
        _userContext.UserId.Returns(1);

        var result = await Controller().Update(new UpdateUserRequest("", ""));

        Assert.IsType<OkResult>(result);
        await _users.DidNotReceive().UpdateUsernameAsync(Arg.Any<int>(), Arg.Any<string>());
        await _users.DidNotReceive().UpdatePasswordAsync(Arg.Any<int>(), Arg.Any<byte[]>());
    }

    [Fact]
    public async Task Update_ValidPassword_ReturnsOk()
    {
        _userContext.UserId.Returns(1);
        _users.UpdatePasswordAsync(1, Arg.Any<byte[]>()).Returns(true);

        var result = await Controller().Update(new UpdateUserRequest(null, "newpass"));

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task Update_PasswordUserNotFound_Returns404()
    {
        _userContext.UserId.Returns(99);
        _users.UpdatePasswordAsync(99, Arg.Any<byte[]>()).Returns(false);

        var result = await Controller().Update(new UpdateUserRequest(null, "newpass"));

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Update_ValidUsername_ReturnsOk()
    {
        _userContext.UserId.Returns(1);
        _users.UpdateUsernameAsync(1, "newname").Returns(true);

        var result = await Controller().Update(new UpdateUserRequest("newname", null));

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task Update_UsernameTaken_ReturnsConflict()
    {
        _userContext.UserId.Returns(1);
        _users.UpdateUsernameAsync(1, "taken").Returns((bool?)null);

        var result = await Controller().Update(new UpdateUserRequest("taken", null));

        Assert.IsType<ConflictResult>(result);
    }

    [Fact]
    public async Task Update_UsernameUserNotFound_Returns404()
    {
        _userContext.UserId.Returns(99);
        _users.UpdateUsernameAsync(99, "newname").Returns(false);

        var result = await Controller().Update(new UpdateUserRequest("newname", null));

        Assert.IsType<NotFoundResult>(result);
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
