using BookBuddy.Api.Controllers;
using BookBuddy.Api.Infrastructure;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;

namespace BookBuddy.Tests.Unit;

public class BookControllerTests
{
    private readonly IBookRepository _repo = Substitute.For<IBookRepository>();
    private readonly IUserContext _userContext = Substitute.For<IUserContext>();
    private BookController Controller() => new(_repo, _userContext);

    private static UserResponse Alice => new(1, "alice", null);

    // --- GetAll / Library ---

    [Fact]
    public async Task GetLibrary_ReturnsBooks()
    {
        _userContext.UserId.Returns(1);
        var books = new List<BookDto>
        {
            new(1, Alice, "Dune", "Herbert", null, null, null, null, null, false)
        };
        _repo.GetLibraryAsync(1).Returns(books);

        var result = await Controller().GetAll();

        Assert.Equal(books, result);
    }

    [Fact]
    public async Task GetLibrary_EmptyLibrary_ReturnsEmptyList()
    {
        _userContext.UserId.Returns(1);
        _repo.GetLibraryAsync(1).Returns(new List<BookDto>());

        var result = await Controller().GetAll();

        Assert.Empty(result);
    }

    // --- GetById ---

    [Fact]
    public async Task GetById_Found_ReturnsBook()
    {
        var book = new BookDto(1, Alice, "T", "Author", null, null, null, null, null, false);
        _repo.GetByIdAsync(1).Returns(book);

        var result = await Controller().GetById(1);

        Assert.Equal(book, result.Value);
    }

    [Fact]
    public async Task GetById_NotFound_Returns404()
    {
        _repo.GetByIdAsync(99).Returns((BookDto?)null);

        var result = await Controller().GetById(99);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    // --- Create ---

    [Fact]
    public async Task Create_EmptyTitleAndIsbn_ReturnsBadRequest()
    {
        _userContext.UserId.Returns(1);
        var result = await Controller().Create(new CreateBookRequest("", null, null, null));
        Assert.IsType<BadRequestResult>(result.Result);
    }

    [Fact]
    public async Task Create_WhitespaceTitleAndIsbn_ReturnsBadRequest()
    {
        _userContext.UserId.Returns(1);
        var result = await Controller().Create(new CreateBookRequest("   ", null, null, null));
        Assert.IsType<BadRequestResult>(result.Result);
    }

    [Fact]
    public async Task Create_EmptyTitleWithIsbn_ReturnsCreated()
    {
        _userContext.UserId.Returns(1);
        _repo.CreateAsync(Arg.Any<CreateBookRequest>(), 1).Returns(42);

        var result = await Controller().Create(new CreateBookRequest("", null, "978-3-608-93271-8", null));

        Assert.IsType<CreatedResult>(result.Result);
    }

    [Fact]
    public async Task Create_Valid_ReturnsCreatedWithLocation()
    {
        _userContext.UserId.Returns(1);
        _repo.CreateAsync(Arg.Any<CreateBookRequest>(), 1).Returns(42);

        var result = await Controller().Create(new CreateBookRequest("Title", null, null, null));

        var created = Assert.IsType<CreatedResult>(result.Result);
        Assert.Equal("/books/42", created.Location);
        Assert.Equal(42, ((CreateBookResponse)created.Value!).BookId);
    }

    // --- Update ---

    [Fact]
    public async Task Update_Found_ReturnsOk()
    {
        _repo.UpdateAsync(1, Arg.Any<UpdateBookRequest>()).Returns(true);

        var result = await Controller().Update(1, new UpdateBookRequest("New", null, null, null));

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public async Task Update_NotFound_Returns404()
    {
        _repo.UpdateAsync(99, Arg.Any<UpdateBookRequest>()).Returns(false);

        var result = await Controller().Update(99, new UpdateBookRequest("New", null, null, null));

        Assert.IsType<NotFoundResult>(result);
    }

    // --- Delete ---

    [Fact]
    public async Task Delete_Found_ReturnsNoContent()
    {
        _userContext.UserId.Returns(1);
        _repo.DeleteAsync(1, 1).Returns(true);

        var result = await Controller().Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_NotFound_Returns404()
    {
        _userContext.UserId.Returns(1);
        _repo.DeleteAsync(99, 1).Returns(false);

        var result = await Controller().Delete(99);

        Assert.IsType<NotFoundResult>(result);
    }

    // --- Loan ---

    [Fact]
    public async Task Loan_Success_ReturnsCreated()
    {
        _repo.LoanAsync(1, null).Returns(LoanResult.Success);

        var result = await Controller().Loan(1, new LoanRequest(null));

        Assert.IsType<CreatedResult>(result);
    }

    [Fact]
    public async Task Loan_NotFound_Returns404()
    {
        _repo.LoanAsync(99, null).Returns(LoanResult.NotFound);

        var result = await Controller().Loan(99, new LoanRequest(null));

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Loan_AlreadyLoaned_ReturnsConflict()
    {
        _repo.LoanAsync(1, null).Returns(LoanResult.AlreadyLoaned);

        var result = await Controller().Loan(1, new LoanRequest(null));

        Assert.IsType<ConflictResult>(result);
    }

    [Fact]
    public async Task Loan_UnknownResult_Returns500()
    {
        _repo.LoanAsync(1, null).Returns((LoanResult)99);

        var result = await Controller().Loan(1, new LoanRequest(null));

        Assert.IsType<StatusCodeResult>(result);
        Assert.Equal(500, ((StatusCodeResult)result).StatusCode);
    }

    // --- ReturnLoan ---

    [Fact]
    public async Task ReturnLoan_Success_ReturnsNoContent()
    {
        _repo.ReturnLoanAsync(1).Returns(true);

        var result = await Controller().ReturnLoan(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task ReturnLoan_NothingLoaned_ReturnsConflict()
    {
        _repo.ReturnLoanAsync(1).Returns(false);

        var result = await Controller().ReturnLoan(1);

        Assert.IsType<ConflictResult>(result);
    }
}
