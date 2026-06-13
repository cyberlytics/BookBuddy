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

    [Fact]
    public async Task GetLibraryAsync_EmptyLibrary_ReturnsEmptyList()
    {
        var id = (await Repo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;

        var books = await Repo().GetLibraryAsync(id);

        Assert.Empty(books);
    }

    [Fact]
    public async Task GetLibraryAsync_WithBooks_ReturnsBooks()
    {
        var id = (await Repo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;
        var bookRepo = new BookRepository(_fixture.Configuration);
        await bookRepo.CreateAsync(new CreateBookRequest(id, "LibraryBook", null, null, null));

        var books = await Repo().GetLibraryAsync(id);

        Assert.NotEmpty(books);
        Assert.Contains(books, b => b.OwnerId == id);
    }
}
