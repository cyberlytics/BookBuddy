using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using BookBuddy.Tests.Infrastructure;

namespace BookBuddy.Tests.Integration;

[Collection("Database")]
public class BookRepositoryTests
{
    private readonly DatabaseFixture _fixture;

    public BookRepositoryTests(DatabaseFixture fixture) => _fixture = fixture;

    private BookRepository BookRepo() => new(_fixture.Configuration);
    private UserRepository UserRepo() => new(_fixture.Configuration);

    private static string UniqueName() => $"u_{Guid.NewGuid():N}"[..20];

    private async Task<int> CreateUserAsync() =>
        (await UserRepo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;

    private async Task<int> CreateBookAsync(int ownerId, string title = "Test Book") =>
        await BookRepo().CreateAsync(new CreateBookRequest(title, "Author", null, null), ownerId);

    // --- GetAll / Library ---

    [Fact]
    public async Task GetLibraryAsync_EmptyLibrary_ReturnsEmptyList()
    {
        var id = (await UserRepo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;

        var books = await BookRepo().GetLibraryAsync(id);

        Assert.Empty(books);
    }

    [Fact]
    public async Task GetLibraryAsync_WithBooks_ReturnsBooks()
    {
        var id = (await UserRepo().CreateAsync(UniqueName(), PasswordHasher.Hash("pass")))!.Value;
        var bookRepo = new BookRepository(_fixture.Configuration);
        await bookRepo.CreateAsync(new CreateBookRequest("LibraryBook", null, null, null), id);

        var books = await BookRepo().GetLibraryAsync(id);

        Assert.NotEmpty(books);
        Assert.Contains(books, b => b.Owner.UserId == id);
    }

    // --- GetById ---

    [Fact]
    public async Task GetByIdAsync_Exists_ReturnsBook()
    {
        var ownerId = await CreateUserAsync();
        var bookId = await CreateBookAsync(ownerId, "Unique Title");

        var book = await BookRepo().GetByIdAsync(bookId);

        Assert.NotNull(book);
        Assert.Equal("Unique Title", book.Title);
        Assert.Equal(ownerId, book.Owner.UserId);
    }

    [Fact]
    public async Task GetByIdAsync_NotExists_ReturnsNull()
    {
        var book = await BookRepo().GetByIdAsync(999_999);
        Assert.Null(book);
    }

    // --- Create ---

    [Fact]
    public async Task CreateAsync_ReturnsPositiveId()
    {
        var ownerId = await CreateUserAsync();
        var bookId = await CreateBookAsync(ownerId);
        Assert.True(bookId > 0);
    }

    // [Fact]
    // public async Task CreateAsync_BookAppearsInGetAll()
    // {
    //     var ownerId = await CreateUserAsync();
    //     var bookId = await CreateBookAsync(ownerId, "FindMe");

    //     var books = await BookRepo().GetAllAsync();

    //     Assert.Contains(books, b => b.BookID == bookId && b.Title == "FindMe");
    // }

    // --- Update ---

    [Fact]
    public async Task UpdateAsync_ExistingBook_ReturnsTrueAndUpdatesTitle()
    {
        var ownerId = await CreateUserAsync();
        var bookId = await CreateBookAsync(ownerId, "Old");

        var updated = await BookRepo().UpdateAsync(bookId, new UpdateBookRequest("New", null, null, null));

        Assert.True(updated);
        var book = await BookRepo().GetByIdAsync(bookId);
        Assert.Equal("New", book!.Title);
    }

    [Fact]
    public async Task UpdateAsync_NotExists_ReturnsFalse()
    {
        var updated = await BookRepo().UpdateAsync(999_999, new UpdateBookRequest("X", null, null, null));
        Assert.False(updated);
    }

    [Fact]
    public async Task UpdateAsync_NullFieldsNotOverwritten()
    {
        var ownerId = await CreateUserAsync();
        var bookId = await CreateBookAsync(ownerId, "Original");

        await BookRepo().UpdateAsync(bookId, new UpdateBookRequest(null, null, null, null));

        var book = await BookRepo().GetByIdAsync(bookId);
        Assert.Equal("Original", book!.Title);
    }

    // --- Loan ---

    [Fact]
    public async Task LoanAsync_Success_ReturnsSuccess()
    {
        var ownerId = await CreateUserAsync();
        var bookId = await CreateBookAsync(ownerId);

        var result = await BookRepo().LoanAsync(bookId, null);

        Assert.Equal(LoanResult.Success, result);
    }

    [Fact]
    public async Task LoanAsync_AlreadyLoaned_ReturnsAlreadyLoaned()
    {
        var ownerId = await CreateUserAsync();
        var bookId = await CreateBookAsync(ownerId);
        await BookRepo().LoanAsync(bookId, null);

        var result = await BookRepo().LoanAsync(bookId, null);

        Assert.Equal(LoanResult.AlreadyLoaned, result);
    }

    [Fact]
    public async Task LoanAsync_NotExists_ReturnsNotFound()
    {
        var result = await BookRepo().LoanAsync(999_999, null);
        Assert.Equal(LoanResult.NotFound, result);
    }

    // --- ReturnLoan ---

    [Fact]
    public async Task ReturnLoanAsync_ActiveLoan_ReturnsTrue()
    {
        var ownerId = await CreateUserAsync();
        var bookId = await CreateBookAsync(ownerId);
        await BookRepo().LoanAsync(bookId, null);

        var returned = await BookRepo().ReturnLoanAsync(bookId);

        Assert.True(returned);
    }

    [Fact]
    public async Task ReturnLoanAsync_NoActiveLoan_ReturnsFalse()
    {
        var ownerId = await CreateUserAsync();
        var bookId = await CreateBookAsync(ownerId);

        var returned = await BookRepo().ReturnLoanAsync(bookId);

        Assert.False(returned);
    }

    [Fact]
    public async Task ReturnLoanAsync_AfterReturn_CanLoanAgain()
    {
        var ownerId = await CreateUserAsync();
        var bookId = await CreateBookAsync(ownerId);
        await BookRepo().LoanAsync(bookId, null);
        await BookRepo().ReturnLoanAsync(bookId);

        var result = await BookRepo().LoanAsync(bookId, null);

        Assert.Equal(LoanResult.Success, result);
    }

    // --- GetLibrary ---

    [Fact]
    public async Task GetLibraryAsync_OwnBook_Included()
    {
        var ownerId = await CreateUserAsync();
        var bookId = await CreateBookAsync(ownerId, "MyBook");

        var library = await BookRepo().GetLibraryAsync(ownerId);

        Assert.Contains(library, b => b.BookId == bookId && b.Owner.UserId == ownerId);
    }

    [Fact]
    public async Task GetLibraryAsync_NoBooks_ReturnsEmpty()
    {
        var ownerId = await CreateUserAsync();

        var library = await BookRepo().GetLibraryAsync(ownerId);

        Assert.Empty(library);
    }

    [Fact]
    public async Task GetLibraryAsync_LoanedBook_ContainsLoanInfo()
    {
        var ownerId = await CreateUserAsync();
        var borrowerId = await CreateUserAsync();
        var bookId = await CreateBookAsync(ownerId);
        await BookRepo().LoanAsync(bookId, borrowerId);

        var library = await BookRepo().GetLibraryAsync(ownerId);

        var book = Assert.Single(library, b => b.BookId == bookId);
        Assert.NotNull(book.LoanTo);
        Assert.Equal(borrowerId, book.LoanTo!.UserId);
    }
}
