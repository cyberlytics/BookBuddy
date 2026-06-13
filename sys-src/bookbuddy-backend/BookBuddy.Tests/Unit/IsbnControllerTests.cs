using BookBuddy.Api.Controllers;
using BookBuddy.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookBuddy.Tests.Unit;

public class IsbnControllerTests
{
    private readonly IsbnController _controller = new();

    [Fact]
    public void Lookup_ReturnsStubWithPassedIsbn()
    {
        var result = _controller.Lookup("978-3-16-148410-0");

        var value = Assert.IsType<ActionResult<IsbnLookupResponse>>(result).Value;
        Assert.NotNull(value);
        Assert.Equal("978-3-16-148410-0", value.Isbn);
    }

    [Fact]
    public void Lookup_ReturnsNonNullTitle()
    {
        var result = _controller.Lookup("1234567890");

        var value = result.Value;
        Assert.NotNull(value?.Title);
    }
}
