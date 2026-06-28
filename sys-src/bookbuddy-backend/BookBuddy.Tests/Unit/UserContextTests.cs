using System.Security.Claims;
using BookBuddy.Api.Infrastructure;
using Microsoft.AspNetCore.Http;
using NSubstitute;

namespace BookBuddy.Tests.Unit;

public class UserContextTests
{
    private static IHttpContextAccessor AccessorWith(int? userId)
    {
        var accessor = Substitute.For<IHttpContextAccessor>();
        var httpContext = new DefaultHttpContext();

        if (userId.HasValue)
        {
            var identity = new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString())],
                "test");
            httpContext.User = new ClaimsPrincipal(identity);
        }

        accessor.HttpContext.Returns(httpContext);
        return accessor;
    }

    [Fact]
    public void UserId_ValidClaim_ReturnsId()
    {
        var ctx = new UserContext(AccessorWith(42));

        Assert.Equal(42, ctx.UserId);
    }

    [Fact]
    public void UserId_MissingClaim_Throws()
    {
        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns(new DefaultHttpContext());

        var ctx = new UserContext(accessor);

        Assert.Throws<InvalidOperationException>(() => ctx.UserId);
    }

    [Fact]
    public void UserId_NullHttpContext_Throws()
    {
        var accessor = Substitute.For<IHttpContextAccessor>();
        accessor.HttpContext.Returns((HttpContext?)null);

        var ctx = new UserContext(accessor);

        Assert.Throws<InvalidOperationException>(() => ctx.UserId);
    }
}
