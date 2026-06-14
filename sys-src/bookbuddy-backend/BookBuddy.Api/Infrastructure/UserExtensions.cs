using System.Security.Claims;

namespace BookBuddy.Api.Infrastructure;

public static class UserExtensions
{
    public static int GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("UserId claim is missing.");

        if (!int.TryParse(value, out var userId))
            throw new InvalidOperationException("UserId claim is invalid.");

        return userId;
    }
}
