using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using BookBuddy.Tests.Infrastructure;

namespace BookBuddy.Tests.Integration;

[Collection("Database")]
public class UserRepositoryTests
{
    private readonly DatabaseFixture _fixture;

    public UserRepositoryTests(DatabaseFixture fixture) => _fixture = fixture;

    private UserRepository Repo() => new(_fixture.Configuration);

    private static string UniqueName(string prefix = "u") =>
        $"{prefix}_{Guid.NewGuid():N}"[..20];

    [Fact]
    public async Task CreateAsync_NewUser_ReturnsPositiveId()
    {
        var id = await Repo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass"));
        Assert.NotNull(id);
        Assert.True(id > 0);
    }

    [Fact]
    public async Task CreateAsync_DuplicateUsername_ReturnsNull()
    {
        var name = UniqueName();
        var hash = PasswordHasher.Hash("pass");
        await Repo().CreateAsync(name, hash);
        var id2 = await Repo().CreateAsync(name, hash);
        Assert.Null(id2);
    }

    [Fact]
    public async Task GetByIdAsync_Exists_ReturnsCorrectUsername()
    {
        var name = UniqueName();
        var id = (await Repo().CreateAsync(name, PasswordHasher.Hash("pass")))!.Value;

        var user = await Repo().GetByIdAsync(id);

        Assert.NotNull(user);
        Assert.Equal(name, user.Username);
        Assert.Equal(id, user.UserId);
    }

    [Fact]
    public async Task GetByIdAsync_NotExists_ReturnsNull()
    {
        var user = await Repo().GetByIdAsync(999_999);
        Assert.Null(user);
    }

    [Fact]
    public async Task UpdatePasswordAsync_Exists_ReturnsTrue()
    {
        var id = (await Repo().CreateAsync(UniqueName(), PasswordHasher.Hash("old")))!.Value;

        var updated = await Repo().UpdatePasswordAsync(id, PasswordHasher.Hash("new"));

        Assert.True(updated);
    }

    [Fact]
    public async Task UpdatePasswordAsync_NotExists_ReturnsFalse()
    {
        var updated = await Repo().UpdatePasswordAsync(999_999, PasswordHasher.Hash("x"));
        Assert.False(updated);
    }

    [Fact]
    public async Task SoftDeleteAsync_Exists_ReturnsTrue()
    {
        var id = (await Repo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;

        var deleted = await Repo().SoftDeleteAsync(id);

        Assert.True(deleted);
    }

    [Fact]
    public async Task SoftDeleteAsync_AlreadyDeleted_ReturnsFalse()
    {
        var id = (await Repo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;
        await Repo().SoftDeleteAsync(id);

        var deleted = await Repo().SoftDeleteAsync(id);

        Assert.False(deleted);
    }

    [Fact]
    public async Task SoftDeleteAsync_DeletedUserNotReturnedByGetById()
    {
        var id = (await Repo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;
        await Repo().SoftDeleteAsync(id);

        var user = await Repo().GetByIdAsync(id);

        Assert.Null(user);
    }

    // --- GetByUsernameAsync ---

    [Fact]
    public async Task GetByUsernameAsync_Exists_ReturnsId()
    {
        var name = UniqueName();
        var id = (await Repo().CreateAsync(name, PasswordHasher.Hash("pass")))!.Value;

        var result = await Repo().GetByUsernameAsync(name);

        Assert.Equal(id, result);
    }

    [Fact]
    public async Task GetByUsernameAsync_NotExists_ReturnsNull()
    {
        var result = await Repo().GetByUsernameAsync("definitely_not_there_xyz");

        Assert.Null(result);
    }

    // --- GetForLoginAsync ---

    [Fact]
    public async Task GetForLoginAsync_Exists_ReturnsUserIdAndHash()
    {
        var name = UniqueName();
        var hash = PasswordHasher.Hash("mypassword");
        var id = (await Repo().CreateAsync(name, hash))!.Value;

        var result = await Repo().GetForLoginAsync(name);

        Assert.NotNull(result);
        Assert.Equal(id, result.Value.UserId);
        Assert.Equal(hash, result.Value.PasswordHash);
    }

    [Fact]
    public async Task GetForLoginAsync_NotExists_ReturnsNull()
    {
        var result = await Repo().GetForLoginAsync("ghost_user_xyz");

        Assert.Null(result);
    }

    // --- UpdateDisplayNameAsync ---

    [Fact]
    public async Task UpdateDisplayNameAsync_Exists_ReturnsTrue()
    {
        var id = (await Repo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;

        var updated = await Repo().UpdateDisplayNameAsync(id, "Max Mustermann");

        Assert.True(updated);
    }

    [Fact]
    public async Task UpdateDisplayNameAsync_Exists_DisplayNameReflectedInGetById()
    {
        var id = (await Repo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;
        await Repo().UpdateDisplayNameAsync(id, "My Name");

        var user = await Repo().GetByIdAsync(id);

        Assert.Equal("My Name", user!.DisplayName);
    }

    [Fact]
    public async Task UpdateDisplayNameAsync_NotExists_ReturnsFalse()
    {
        var updated = await Repo().UpdateDisplayNameAsync(999_999, "Name");

        Assert.False(updated);
    }

    // --- UpdateUsernameAsync ---

    [Fact]
    public async Task UpdateUsernameAsync_Exists_ReturnsTrue()
    {
        var id = (await Repo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;
        var newName = UniqueName("new");

        var result = await Repo().UpdateUsernameAsync(id, newName);

        Assert.True(result);
    }

    [Fact]
    public async Task UpdateUsernameAsync_DuplicateUsername_ReturnsNull()
    {
        var taken = UniqueName("taken");
        await Repo().CreateAsync(taken, PasswordHasher.Hash("pass"));
        var id = (await Repo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;

        var result = await Repo().UpdateUsernameAsync(id, taken);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateUsernameAsync_NotExists_ReturnsFalse()
    {
        var result = await Repo().UpdateUsernameAsync(999_999, UniqueName());

        Assert.False(result);
    }
}
