using Microsoft.AspNetCore.Mvc;
using BookBuddy.Api.Models;
using BookBuddy.Api.Repositories;
using BookBuddy.Api.Infrastructure;

namespace BookBuddy.Api.Controllers;

[ApiController]
[Route("api/books")]
public class BookController : ControllerBase
{
    private readonly IBookRepository _bookRepository;
    private readonly IUserContext _userContext;

    public BookController(IBookRepository bookRepository, IUserContext userContext)
    {
        _bookRepository = bookRepository;
        _userContext = userContext;
    }

    [HttpGet]
    public async Task<IEnumerable<BookDto>> GetAll()
    {
        var userId = _userContext.UserId;
        return await _bookRepository.GetLibraryAsync(userId);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetById(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null) return NotFound();
        return book;
    }

    [HttpPost]
    public async Task<ActionResult<CreateBookResponse>> Create([FromBody] CreateBookRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title) && string.IsNullOrWhiteSpace(request.Isbn)) return BadRequest();

        var userId = _userContext.UserId;
        var bookId = await _bookRepository.CreateAsync(request, userId);
        var response = new CreateBookResponse(bookId);
        return Created($"/books/{bookId}", response);
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBookRequest request)
    {
        var updated = await _bookRepository.UpdateAsync(id, request);
        return updated ? Ok() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ownerId = _userContext.UserId;
        var deleted = await _bookRepository.DeleteAsync(id, ownerId);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id:int}/loan")]
    public async Task<IActionResult> Loan(int id, [FromBody] LoanRequest request)
    {
        var result = await _bookRepository.LoanAsync(id, request.UserId);
        return result switch
        {
            LoanResult.Success       => Created($"/books/{id}/loan", null),
            LoanResult.NotFound      => NotFound(),
            LoanResult.AlreadyLoaned => Conflict(),
            _                        => StatusCode(StatusCodes.Status500InternalServerError)
        };
    }

    [HttpDelete("{id:int}/loan")]
    public async Task<IActionResult> ReturnLoan(int id)
    {
        var returned = await _bookRepository.ReturnLoanAsync(id);
        return returned ? NoContent() : Conflict(); // 409: nothing currently loaned
    }
}
