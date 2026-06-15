namespace BookBuddy.Api.Infrastructure;

using Microsoft.AspNetCore.Http;
using System.Security.Claims;

public class UserContext : IUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int UserId
    {
        get
        {
            var value = _httpContextAccessor.HttpContext?.User
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException("UserId claim is missing.");

            if (!int.TryParse(value, out var userId))
                throw new InvalidOperationException("UserId claim is invalid.");

            return userId;
        }
    }
}
