using System.Security.Claims;
using System.Text.Encodings.Web;
using BookBuddy.Api.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace BookBuddy.Tests.Unit;

public class SessionAuthenticationHandlerTests
{
    private readonly ISessionService _sessions = Substitute.For<ISessionService>();

    private async Task<(SessionAuthenticationHandler handler, DefaultHttpContext context)> BuildHandler()
    {
        var optionsMonitor = Substitute.For<IOptionsMonitor<AuthenticationSchemeOptions>>();
        optionsMonitor.Get(Arg.Any<string>()).Returns(new AuthenticationSchemeOptions());
        optionsMonitor.CurrentValue.Returns(new AuthenticationSchemeOptions());

        var handler = new SessionAuthenticationHandler(
            optionsMonitor,
            NullLoggerFactory.Instance,
            UrlEncoder.Default,
            _sessions);

        var httpContext = new DefaultHttpContext();
        var scheme = new AuthenticationScheme("Bearer", null, typeof(SessionAuthenticationHandler));
        await handler.InitializeAsync(scheme, httpContext);

        return (handler, httpContext);
    }

    // --- No header ---

    [Fact]
    public async Task NoAuthorizationHeader_ReturnsNoResult()
    {
        var (handler, _) = await BuildHandler();

        var result = await handler.AuthenticateAsync();

        Assert.False(result.Succeeded);
        Assert.Null(result.Failure);
    }

    // --- Bad scheme ---

    [Fact]
    public async Task NonBearerScheme_ReturnsFail()
    {
        var (handler, ctx) = await BuildHandler();
        ctx.Request.Headers["Authorization"] = "Basic dXNlcjpwYXNz";

        var result = await handler.AuthenticateAsync();

        Assert.False(result.Succeeded);
        Assert.NotNull(result.Failure);
    }

    // --- Invalid GUID ---

    [Fact]
    public async Task InvalidGuid_ReturnsFail()
    {
        var (handler, ctx) = await BuildHandler();
        ctx.Request.Headers["Authorization"] = "Bearer not-a-guid";

        var result = await handler.AuthenticateAsync();

        Assert.False(result.Succeeded);
        Assert.NotNull(result.Failure);
    }

    // --- Expired / unknown session ---

    [Fact]
    public async Task SessionNotFound_ReturnsFail()
    {
        var sessionId = Guid.NewGuid();
        _sessions.ValidateAndRefreshAsync(sessionId).Returns((int?)null);

        var (handler, ctx) = await BuildHandler();
        ctx.Request.Headers["Authorization"] = $"Bearer {sessionId}";

        var result = await handler.AuthenticateAsync();

        Assert.False(result.Succeeded);
        Assert.NotNull(result.Failure);
    }

    // --- Valid session ---

    [Fact]
    public async Task ValidSession_ReturnsSuccess()
    {
        var sessionId = Guid.NewGuid();
        _sessions.ValidateAndRefreshAsync(sessionId).Returns(42);

        var (handler, ctx) = await BuildHandler();
        ctx.Request.Headers["Authorization"] = $"Bearer {sessionId}";

        var result = await handler.AuthenticateAsync();

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task ValidSession_PrincipalHasNameIdentifierClaim()
    {
        var sessionId = Guid.NewGuid();
        _sessions.ValidateAndRefreshAsync(sessionId).Returns(42);

        var (handler, ctx) = await BuildHandler();
        ctx.Request.Headers["Authorization"] = $"Bearer {sessionId}";

        var result = await handler.AuthenticateAsync();

        var claim = result.Principal!.FindFirst(ClaimTypes.NameIdentifier);
        Assert.NotNull(claim);
        Assert.Equal("42", claim.Value);
    }

    [Fact]
    public async Task ValidSession_ValidateAndRefreshCalledWithCorrectId()
    {
        var sessionId = Guid.NewGuid();
        _sessions.ValidateAndRefreshAsync(sessionId).Returns(7);

        var (handler, ctx) = await BuildHandler();
        ctx.Request.Headers["Authorization"] = $"Bearer {sessionId}";

        await handler.AuthenticateAsync();

        await _sessions.Received(1).ValidateAndRefreshAsync(sessionId);
    }
}
