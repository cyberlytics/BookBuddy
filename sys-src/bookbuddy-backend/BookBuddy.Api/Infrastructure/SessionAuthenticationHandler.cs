using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace BookBuddy.Api.Infrastructure;

public class SessionAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly ISessionService _sessionService;

    public SessionAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISessionService sessionService)
        : base(options, logger, encoder)
    {
        _sessionService = sessionService;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.ContainsKey("Authorization"))
            return AuthenticateResult.NoResult();

        var authHeader = Request.Headers["Authorization"].ToString();

        if (!authHeader.StartsWith("Bearer "))
            return AuthenticateResult.Fail("Invalid scheme");

        var raw = authHeader["Bearer ".Length..].Trim();

        if (!Guid.TryParse(raw, out var sessionId))
            return AuthenticateResult.Fail("Invalid session id");

        var userId = await _sessionService.ValidateAndRefreshAsync(sessionId);

        if (userId is null)
            return AuthenticateResult.Fail("Session invalid or expired");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString())
        };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }
}
