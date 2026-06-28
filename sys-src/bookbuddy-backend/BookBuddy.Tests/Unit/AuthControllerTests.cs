using BookBuddy.Api.Controllers;
using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using NSubstitute;

namespace BookBuddy.Tests.Unit;

public class AuthControllerTests
{
    private readonly ISessionService _sessions = Substitute.For<ISessionService>();
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IConfiguration _config = Substitute.For<IConfiguration>();

    private AuthController Controller(string? authHeader = null)
    {
        var httpContext = new DefaultHttpContext();
        if (authHeader is not null)
            httpContext.Request.Headers["Authorization"] = authHeader;

        return new AuthController(_config, _sessions, _users)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
    }

    // --- Login ---

    [Fact]
    public async Task Login_UserNotFound_ReturnsUnauthorized()
    {
        _users.GetForLoginAsync("unknown").Returns((ValueTuple<int, byte[]>?)null);

        var result = await Controller().Login(new AuthController.LoginRequest("unknown", "pw"));

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsUnauthorized()
    {
        var hash = PasswordHasher.Hash("correctPassword");
        _users.GetForLoginAsync("alice").Returns((1, hash));

        var result = await Controller().Login(new AuthController.LoginRequest("alice", "wrongPassword"));

        Assert.IsType<UnauthorizedResult>(result);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkWithToken()
    {
        var hash = PasswordHasher.Hash("secret");
        var token = Guid.NewGuid();
        _users.GetForLoginAsync("alice").Returns((1, hash));
        _sessions.CreateAsync(1).Returns(token);

        var result = await Controller().Login(new AuthController.LoginRequest("alice", "secret"));

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public async Task Login_ValidCredentials_ResponseContainsTokenAndUserId()
    {
        var hash = PasswordHasher.Hash("secret");
        var token = Guid.NewGuid();
        _users.GetForLoginAsync("alice").Returns((1, hash));
        _sessions.CreateAsync(1).Returns(token);

        var result = await Controller().Login(new AuthController.LoginRequest("alice", "secret"));

        var ok = Assert.IsType<OkObjectResult>(result);
        var json = System.Text.Json.JsonSerializer.Serialize(ok.Value);
        Assert.Contains(token.ToString(), json);
        Assert.Contains("1", json);
    }

    // --- Logout ---

    [Fact]
    public async Task Logout_MissingHeader_ReturnsBadRequest()
    {
        var result = await Controller().Logout();

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task Logout_InvalidGuid_ReturnsBadRequest()
    {
        var result = await Controller("Bearer not-a-guid").Logout();

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task Logout_ValidSession_ReturnsNoContent()
    {
        var sessionId = Guid.NewGuid();

        var result = await Controller($"Bearer {sessionId}").Logout();

        Assert.IsType<NoContentResult>(result);
        await _sessions.Received(1).LogoutAsync(sessionId);
    }

    // --- Register ---

    [Fact]
    public async Task Register_DuplicateUsername_ReturnsConflict()
    {
        _users.CreateAsync(Arg.Any<string>(), Arg.Any<byte[]>(), Arg.Any<string?>())
              .Returns((int?)null);

        var result = await Controller().Register(new AuthController.RegisterRequest("alice", "pw"));

        Assert.IsType<ConflictObjectResult>(result);
    }

    [Fact]
    public async Task Register_Valid_ReturnsOkWithToken()
    {
        var token = Guid.NewGuid();
        _users.CreateAsync("newuser", Arg.Any<byte[]>(), null).Returns(42);
        _sessions.CreateAsync(42).Returns(token);

        var result = await Controller().Register(new AuthController.RegisterRequest("newuser", "pw"));

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.NotNull(ok.Value);
    }

    [Fact]
    public async Task Register_Valid_SessionCreatedForNewUser()
    {
        var token = Guid.NewGuid();
        _users.CreateAsync("newuser", Arg.Any<byte[]>(), null).Returns(42);
        _sessions.CreateAsync(42).Returns(token);

        await Controller().Register(new AuthController.RegisterRequest("newuser", "pw"));

        await _sessions.Received(1).CreateAsync(42);
    }

    [Fact]
    public async Task Register_WithDisplayName_PassedToRepository()
    {
        var token = Guid.NewGuid();
        _users.CreateAsync("newuser", Arg.Any<byte[]>(), "Max Mustermann").Returns(5);
        _sessions.CreateAsync(5).Returns(token);

        var result = await Controller().Register(
            new AuthController.RegisterRequest("newuser", "pw", "Max Mustermann"));

        Assert.IsType<OkObjectResult>(result);
        await _users.Received(1).CreateAsync("newuser", Arg.Any<byte[]>(), "Max Mustermann");
    }
}
