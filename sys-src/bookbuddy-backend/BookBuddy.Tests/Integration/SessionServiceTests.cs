using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Repositories;
using BookBuddy.Tests.Infrastructure;

namespace BookBuddy.Tests.Integration;

[Collection("Database")]
public class SessionServiceTests
{
    private readonly DatabaseFixture _fixture;

    public SessionServiceTests(DatabaseFixture fixture) => _fixture = fixture;

    private SessionService Service() => new(_fixture.Configuration);
    private UserRepository UserRepo() => new(_fixture.Configuration);

    private async Task<int> CreateUserAsync()
    {
        var name = $"u_{Guid.NewGuid():N}"[..20];
        return (await UserRepo().CreateAsync(name, PasswordHasher.Hash("pass")))!.Value;
    }

    [Fact]
    public async Task CreateAsync_ValidUser_ReturnsNonEmptyGuid()
    {
        var userId = await CreateUserAsync();

        var token = await Service().CreateAsync(userId);

        Assert.NotEqual(Guid.Empty, token);
    }

    [Fact]
    public async Task ValidateAndRefreshAsync_ValidSession_ReturnsUserId()
    {
        var userId = await CreateUserAsync();
        var token = await Service().CreateAsync(userId);

        var result = await Service().ValidateAndRefreshAsync(token);

        Assert.Equal(userId, result);
    }

    [Fact]
    public async Task ValidateAndRefreshAsync_UnknownSession_ReturnsNull()
    {
        var result = await Service().ValidateAndRefreshAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task LogoutAsync_ValidSession_SessionNoLongerValid()
    {
        var userId = await CreateUserAsync();
        var token = await Service().CreateAsync(userId);

        await Service().LogoutAsync(token);
        var result = await Service().ValidateAndRefreshAsync(token);

        Assert.Null(result);
    }

    [Fact]
    public async Task LogoutAsync_UnknownSession_DoesNotThrow()
    {
        await Service().LogoutAsync(Guid.NewGuid());
    }

    [Fact]
    public async Task CreateAsync_SameUser_ReturnsDifferentTokens()
    {
        var userId = await CreateUserAsync();

        var t1 = await Service().CreateAsync(userId);
        var t2 = await Service().CreateAsync(userId);

        Assert.NotEqual(t1, t2);
    }
}
