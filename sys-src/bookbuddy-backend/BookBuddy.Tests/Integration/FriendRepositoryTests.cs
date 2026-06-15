using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using BookBuddy.Tests.Infrastructure;

namespace BookBuddy.Tests.Integration;

[Collection("Database")]
public class FriendRepositoryTests
{
    private readonly DatabaseFixture _fixture;

    public FriendRepositoryTests(DatabaseFixture fixture) => _fixture = fixture;

    private FriendRepository FriendRepo() => new(_fixture.Configuration);
    private UserRepository UserRepo() => new(_fixture.Configuration);
    private BookRepository BookRepo() => new(_fixture.Configuration);

    private static string UniqueName() => $"u_{Guid.NewGuid():N}"[..20];

    private async Task<int> CreateUserAsync() =>
        (await UserRepo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;

    // --- AddFriend ---

    [Fact]
    public async Task AddFriendAsync_NewFriendship_ReturnsSuccess()
    {
        var a = await CreateUserAsync();
        var b = await CreateUserAsync();

        var result = await FriendRepo().AddFriendAsync(a, b);

        Assert.Equal(AddFriendResult.Success, result);
    }

    [Fact]
    public async Task AddFriendAsync_ReverseOrder_AlsoReturnsSuccess()
    {
        var a = await CreateUserAsync();
        var b = await CreateUserAsync();

        var result = await FriendRepo().AddFriendAsync(b, a);

        Assert.Equal(AddFriendResult.Success, result);
    }

    [Fact]
    public async Task AddFriendAsync_AlreadyFriends_ReturnsConflict()
    {
        var a = await CreateUserAsync();
        var b = await CreateUserAsync();
        await FriendRepo().AddFriendAsync(a, b);

        var result = await FriendRepo().AddFriendAsync(a, b);

        Assert.Equal(AddFriendResult.Conflict, result);
    }

    [Fact]
    public async Task AddFriendAsync_AlreadyFriendsReverseOrder_ReturnsConflict()
    {
        var a = await CreateUserAsync();
        var b = await CreateUserAsync();
        await FriendRepo().AddFriendAsync(a, b);

        var result = await FriendRepo().AddFriendAsync(b, a);

        Assert.Equal(AddFriendResult.Conflict, result);
    }

    [Fact]
    public async Task AddFriendAsync_SelfFriend_ReturnsInvalidTarget()
    {
        var a = await CreateUserAsync();

        var result = await FriendRepo().AddFriendAsync(a, a);

        Assert.Equal(AddFriendResult.InvalidTarget, result);
    }

    [Fact]
    public async Task AddFriendAsync_NonExistentUser_ReturnsInvalidTarget()
    {
        var a = await CreateUserAsync();

        var result = await FriendRepo().AddFriendAsync(a, 999_999);

        Assert.Equal(AddFriendResult.InvalidTarget, result);
    }

    // --- GetFriends ---

    [Fact]
    public async Task GetFriendsAsync_NoFriends_ReturnsEmpty()
    {
        var a = await CreateUserAsync();

        var friends = await FriendRepo().GetFriendsAsync(a);

        Assert.Empty(friends);
    }

    [Fact]
    public async Task GetFriendsAsync_AfterAdd_ReturnsFriend()
    {
        var a = await CreateUserAsync();
        var b = await CreateUserAsync();
        await FriendRepo().AddFriendAsync(a, b);

        var friends = await FriendRepo().GetFriendsAsync(a);

        Assert.Contains(friends, f => f.UserId == b);
    }

    [Fact]
    public async Task GetFriendsAsync_SymmetricView_BothSeeFriend()
    {
        var a = await CreateUserAsync();
        var b = await CreateUserAsync();
        await FriendRepo().AddFriendAsync(a, b);

        var aFriends = await FriendRepo().GetFriendsAsync(a);
        var bFriends = await FriendRepo().GetFriendsAsync(b);

        Assert.Contains(aFriends, f => f.UserId == b);
        Assert.Contains(bFriends, f => f.UserId == a);
    }

    // --- RemoveFriend ---

    [Fact]
    public async Task RemoveFriendAsync_ExistingFriendship_ReturnsTrue()
    {
        var a = await CreateUserAsync();
        var b = await CreateUserAsync();
        await FriendRepo().AddFriendAsync(a, b);

        var removed = await FriendRepo().RemoveFriendAsync(a, b);

        Assert.True(removed);
    }

    [Fact]
    public async Task RemoveFriendAsync_NotFriends_ReturnsFalse()
    {
        var a = await CreateUserAsync();
        var b = await CreateUserAsync();

        var removed = await FriendRepo().RemoveFriendAsync(a, b);

        Assert.False(removed);
    }

    [Fact]
    public async Task RemoveFriendAsync_AfterRemove_FriendshipGone()
    {
        var a = await CreateUserAsync();
        var b = await CreateUserAsync();
        await FriendRepo().AddFriendAsync(a, b);
        await FriendRepo().RemoveFriendAsync(a, b);

        var friends = await FriendRepo().GetFriendsAsync(a);

        Assert.DoesNotContain(friends, f => f.UserId == b);
    }

    [Fact]
    public async Task RemoveFriendAsync_CanRe_AddAfterRemove()
    {
        var a = await CreateUserAsync();
        var b = await CreateUserAsync();
        await FriendRepo().AddFriendAsync(a, b);
        await FriendRepo().RemoveFriendAsync(a, b);

        var result = await FriendRepo().AddFriendAsync(a, b);

        Assert.Equal(AddFriendResult.Success, result);
    }

    // --- GetLibrary with friendship ---

    [Fact]
    public async Task GetLibrary_IncludesFriendsBook()
    {
        var alice = await CreateUserAsync();
        var bob = await CreateUserAsync();
        await FriendRepo().AddFriendAsync(alice, bob);
        var bobBookId = await BookRepo().CreateAsync(new CreateBookRequest("Bob's Book", null, null, null), bob);

        var library = await BookRepo().GetLibraryAsync(alice);

        Assert.Contains(library, b => b.BookId == bobBookId);
    }

    [Fact]
    public async Task GetLibrary_NoFriendship_DoesNotIncludeStrangersBook()
    {
        var alice = await CreateUserAsync();
        var stranger = await CreateUserAsync();
        await BookRepo().CreateAsync(new CreateBookRequest("Stranger Book", null, null, null), stranger);

        var library = await BookRepo().GetLibraryAsync(alice);

        Assert.DoesNotContain(library, b => b.OwnerUsername == stranger.ToString());
    }
}
